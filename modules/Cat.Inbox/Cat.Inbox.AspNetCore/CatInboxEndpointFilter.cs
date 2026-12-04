using System.Security.Cryptography;
using System.Text;
using Cat.Inbox.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.Inbox.AspNetCore;

/// <summary>
/// The work of the filter that <c>WithCatInbox</c> adds to an endpoint.
/// </summary>
internal static class CatInboxEndpointFilter
{
    /// <summary>
    /// How long a claim lasts when the endpoint sets no duration.
    /// </summary>
    internal static readonly TimeSpan DefaultClaimDuration = TimeSpan.FromMinutes(5);

    /// <summary>
    /// The most characters of an inbox key, as the column of the table holds them.
    /// </summary>
    internal const int InboxKeyMaxLength = 128;

    private const int MessageTypeMaxLength = 260;

    private const string HashPrefix = "sha256:";

    /// <summary>
    /// Claims the call in the inbox before the endpoint runs. A call that was handled before gets the repeat status, and a call that another
    /// copy handles right now gets <c>409 Conflict</c>. After a success the mark of the claim is saved with the work, also in a scope of its own,
    /// or by the filter when no save of the work carried it. After a failure the claim is released, so a retry of the provider runs the endpoint again.
    /// </summary>
    internal static async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next,
        Func<EndpointFilterInvocationContext, string?> readId,
        string idSource,
        int repeatStatusCode,
        TimeSpan claimDuration)
    {
        var http = context.HttpContext;
        var services = http.RequestServices;
        var route = RouteOf(http);
        var messageType = route.Length <= MessageTypeMaxLength ? route : route.Substring(0, MessageTypeMaxLength);
        var logger = services.GetService<ILoggerFactory>()?.CreateLogger("Cat.Inbox.AspNetCore");

        var id = readId(context);
        if (string.IsNullOrWhiteSpace(id))
        {
            // A call without an id is handled without the inbox, as a bus message without an id is.
            logger?.LogWarning(
                "The call {Call} has no inbox id in {IdSource}, so it is handled without the inbox. Check the name of the header or the provider.",
                messageType, idSource);
            return await next(context);
        }

        // Opened in this method, because it awaits the endpoint. The mark then follows the work into a scope of its own, such as the one of a command.
        using var handling = CatInboxHandling.Begin();

        var key = InboxKeyOf(route, id!);
        var store = services.GetRequiredService<ICatInboxStore>();
        var holder = Guid.NewGuid().ToString("N");

        var claim = await store.ClaimAsync(key, messageType, holder, claimDuration, http.RequestAborted).ConfigureAwait(false);
        if (claim == CatInboxClaimResult.Handled)
        {
            CatInboxTelemetry.RecordRepeat(messageType, CatInboxTelemetry.OutcomeSkipped);
            logger?.LogDebug(
                "The call {Call} with the inbox id {InboxId} was handled before, so it is skipped with the status {Status}.",
                messageType, id, repeatStatusCode);
            return Results.StatusCode(repeatStatusCode);
        }

        if (claim != CatInboxClaimResult.Claimed)
        {
            var taken = await store.TakeOverAsync(key, holder, claimDuration, CatInboxTakeOverRule.ReleasedOrExpired, http.RequestAborted)
                .ConfigureAwait(false);
            switch (taken)
            {
                case CatInboxTakeOverResult.None:
                    // Another copy handles the call right now, so the provider sends it again later.
                    CatInboxTelemetry.RecordRepeat(messageType, CatInboxTelemetry.OutcomeBusy);
                    logger?.LogInformation(
                        "The call {Call} with the inbox id {InboxId} is handled by another copy right now, so it gets 409 Conflict.",
                        messageType, id);
                    return Results.StatusCode(StatusCodes.Status409Conflict);
                case CatInboxTakeOverResult.Retried:
                    CatInboxTelemetry.RecordRepeat(messageType, CatInboxTelemetry.OutcomeRetried);
                    logger?.LogDebug(
                        "The call {Call} with the inbox id {InboxId} failed before, so this copy retries it.",
                        messageType, id);
                    break;
                default:
                    CatInboxTelemetry.RecordRepeat(messageType, CatInboxTelemetry.OutcomeTakenOver);
                    logger?.LogWarning(
                        "The claim of the call {Call} with the inbox id {InboxId} ran out, so this copy takes it over and runs the work again. The copy that held it crashed or ran longer than the claim duration.",
                        messageType, id);
                    break;
            }
        }

        // The mark rides on the first save of the work, so the work and the mark commit together.
        store.MarkHandled(key);

        object? result;
        try
        {
            result = await next(context);
        }
        catch
        {
            await store.ReleaseAsync(key, holder, CancellationToken.None).ConfigureAwait(false);
            throw;
        }

        if (IsFailure(result))
        {
            await store.ReleaseAsync(key, holder, CancellationToken.None).ConfigureAwait(false);
            return result;
        }

        try
        {
            // An endpoint that saves nothing, such as one that only calls a payment API, still needs its mark.
            await store.SavePendingAsync(CancellationToken.None).ConfigureAwait(false);
        }
        catch
        {
            await store.ReleaseAsync(key, holder, CancellationToken.None).ConfigureAwait(false);
            throw;
        }

        return result;
    }

    /// <summary>
    /// Builds the key of the inbox row: the route, a bar and the id, so two endpoints never share a row.
    /// A key longer than the column becomes <c>sha256:</c> and the SHA-256 of the key in hex.
    /// </summary>
    internal static string InboxKeyOf(string route, string id)
    {
        var key = $"{route}|{id}";
        if (key.Length <= InboxKeyMaxLength)
        {
            return key;
        }

        return HashPrefix + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
    }

    // A typed union such as Results<Ok, BadRequest> hides its status, so the filter looks inside it.
    private static bool IsFailure(object? result) => result switch
    {
        IStatusCodeHttpResult { StatusCode: >= 400 } => true,
        INestedHttpResult nested => IsFailure(nested.Result),
        _ => false
    };

    private static string RouteOf(HttpContext http)
    {
        var route = (http.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? http.Request.Path.Value ?? string.Empty;
        return $"{http.Request.Method} {route}";
    }
}
