using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Cat.Inbox.AspNetCore.Extensions;

/// <summary>
/// Adds the inbox to an endpoint, so a call that was handled before is skipped.
/// </summary>
public static class EndpointConventionBuilderExtensions
{
    /// <summary>
    /// Skips a call whose id was handled before. The id is the value of a header, such as <c>webhook-id</c>.
    /// </summary>
    /// <remarks>
    /// The filter claims the call in the inbox, in a save of its own, before the endpoint runs. The key of the row is the route and the id,
    /// such as <c>POST /webhooks/refund|evt_123</c>. A copy that comes while the claim runs gets <c>409 Conflict</c>.
    /// The mark of the claim rides on the <c>SaveChanges</c> of the endpoint, and the filter saves it when the endpoint saved nothing.
    /// A call that fails releases the claim, so the provider can send it again. A call without the header is handled without the inbox,
    /// and the filter logs a warning. Check the signature of a webhook before this filter, with the SDK of the provider.
    /// </remarks>
    /// <typeparam name="TBuilder">The type of the endpoint builder.</typeparam>
    /// <param name="builder">The endpoint builder.</param>
    /// <param name="header">The name of the header with the id of the call.</param>
    /// <param name="repeatStatusCode">The status that a repeated call gets. The body is empty.</param>
    /// <param name="claimDuration">How long a claim lasts. After a crash, a repeat takes the claim over once it ran out.
    /// Set it longer than the slowest work of the endpoint. Null means 5 minutes.</param>
    /// <returns>The same builder, so calls can be chained.</returns>
    public static TBuilder WithCatInbox<TBuilder>(this TBuilder builder, string header, int repeatStatusCode = StatusCodes.Status200OK,
        TimeSpan? claimDuration = null)
        where TBuilder : IEndpointConventionBuilder
    {
        if (string.IsNullOrWhiteSpace(header))
        {
            throw new ArgumentException("The name of the header is required.", nameof(header));
        }

        var duration = ClaimDurationOf(claimDuration);
        builder.AddEndpointFilter((context, next) => CatInboxEndpointFilter.InvokeAsync(
            context, next, ctx => ctx.HttpContext.Request.Headers[header].ToString(), $"the header {header}", repeatStatusCode, duration));
        return builder;
    }

    /// <summary>
    /// Skips a call whose id was handled before. The id comes from an argument the endpoint already bound, such as the body.
    /// </summary>
    /// <remarks>
    /// Use it for a provider that sends the id in the body. The filter finds the argument by its type, so the endpoint
    /// must have exactly one argument of that type. See the overload with a header for the rest of the rules.
    /// </remarks>
    /// <typeparam name="TBuilder">The type of the endpoint builder.</typeparam>
    /// <typeparam name="TArgument">The type of the bound argument that holds the id.</typeparam>
    /// <param name="builder">The endpoint builder.</param>
    /// <param name="idSelector">Reads the id from the argument.</param>
    /// <param name="repeatStatusCode">The status that a repeated call gets. The body is empty.</param>
    /// <param name="claimDuration">How long a claim lasts. After a crash, a repeat takes the claim over once it ran out.
    /// Set it longer than the slowest work of the endpoint. Null means 5 minutes.</param>
    /// <returns>The same builder, so calls can be chained.</returns>
    public static TBuilder WithCatInbox<TBuilder, TArgument>(this TBuilder builder, Func<TArgument, string?> idSelector,
        int repeatStatusCode = StatusCodes.Status200OK, TimeSpan? claimDuration = null)
        where TBuilder : IEndpointConventionBuilder
    {
        if (idSelector == null)
        {
            throw new ArgumentNullException(nameof(idSelector));
        }

        var duration = ClaimDurationOf(claimDuration);
        builder.AddEndpointFilter((context, next) => CatInboxEndpointFilter.InvokeAsync(
            context, next,
            ctx =>
            {
                var argument = ctx.Arguments.OfType<TArgument>().FirstOrDefault();
                return argument == null ? null : idSelector(argument);
            },
            $"the argument {typeof(TArgument).Name}", repeatStatusCode, duration));
        return builder;
    }

    private static TimeSpan ClaimDurationOf(TimeSpan? claimDuration)
    {
        if (claimDuration is { } duration && duration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(claimDuration), "The claim duration must be longer than zero.");
        }

        return claimDuration ?? CatInboxEndpointFilter.DefaultClaimDuration;
    }
}
