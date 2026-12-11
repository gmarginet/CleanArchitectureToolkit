using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Cat.Responses;
using Cat.Responses.Abstractions;

namespace Cat.Api.Client;

/// <summary>
/// Runs a call of a generated client and turns the outcome into an <see cref="ICatResponse"/>.
/// A failed call looks like any other failed use case, so the caller never needs to catch the exceptions of the client.
/// </summary>
public static class CatApiCall
{
    /// <summary>
    /// Runs a call that returns a value.
    /// </summary>
    /// <typeparam name="TResponse">The type of the value of the call.</typeparam>
    /// <param name="call">The call to run, for example a method of a generated client.</param>
    /// <param name="serviceName">The name of the service that is called. It is used in the error of an unexpected answer.</param>
    /// <param name="cancellationToken">The token of the caller. A cancel by the caller is not turned into a response.</param>
    /// <returns>
    /// A succeeded response with the value, or a failed response with the errors of the service.
    /// The status of the answer picks the type: 400, 401, 403, 404 and 409 map to their own type. Any other 4xx status
    /// maps to <see cref="CatResponseType.BadRequest"/>, because the same call fails again. 408, 429 and everything else
    /// map to <see cref="CatResponseType.InternalServerError"/>, so the call can be tried again.
    /// </returns>
    public static async Task<ICatResponse<TResponse>> ExecuteAsync<TResponse>(
        Func<Task<TResponse>> call,
        string serviceName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return CatResponse.Ok(await call().ConfigureAwait(false));
        }
        catch (Exception ex) when (IsApiFailure(ex, cancellationToken))
        {
            return Fail<TResponse>(ex, serviceName);
        }
    }

    /// <summary>
    /// Runs a call that returns nothing.
    /// </summary>
    /// <param name="call">The call to run, for example a method of a generated client.</param>
    /// <param name="serviceName">The name of the service that is called. It is used in the error of an unexpected answer.</param>
    /// <param name="cancellationToken">The token of the caller. A cancel by the caller is not turned into a response.</param>
    /// <returns>A succeeded response, or a failed response with the errors of the service.</returns>
    public static async Task<ICatResponse> ExecuteAsync(
        Func<Task> call,
        string serviceName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await call().ConfigureAwait(false);
            return CatResponse.Ok();
        }
        catch (Exception ex) when (IsApiFailure(ex, cancellationToken))
        {
            return Fail<object>(ex, serviceName);
        }
    }

    private static bool IsApiFailure(Exception exception, CancellationToken cancellationToken)
        => !cancellationToken.IsCancellationRequested
           && exception is CatApiException or HttpRequestException or JsonException or TaskCanceledException or NotSupportedException;

    private static ICatResponse<TResponse> Fail<TResponse>(Exception exception, string serviceName)
    {
        if (exception is not CatApiException apiException)
        {
            return CatResponse.InternalServerError<TResponse>(Unexpected(serviceName));
        }

        var errors = ReadErrors(BodyOf(apiException));
        if (errors.Length == 0)
        {
            errors = [Unexpected(serviceName)];
        }

        switch (apiException.StatusCode)
        {
            case 400: return CatResponse.BadRequest<TResponse>(errors);
            case 401: return CatResponse.Unauthorized<TResponse>(errors);
            case 403: return CatResponse.Forbidden<TResponse>(errors);
            case 404: return CatResponse.NotFound<TResponse>(errors);
            case 409: return CatResponse.Conflict<TResponse>(errors);
            // A timeout and a rate limit pass, so these two stay a failure that is worth a new try.
            case 408:
            case 429: return CatResponse.InternalServerError<TResponse>(errors);
            case >= 400 and < 500: return CatResponse.BadRequest<TResponse>(errors);
            default: return CatResponse.InternalServerError<TResponse>(errors);
        }
    }

    /// <summary>
    /// Gets the body of a failed answer as JSON text. A generated client keeps the text only for a body it could not read,
    /// so a body that it did read comes back from the model it was read into.
    /// </summary>
    private static string? BodyOf(CatApiException exception)
    {
        if (!string.IsNullOrWhiteSpace(exception.Response) || exception.ResultObject == null)
        {
            return exception.Response;
        }

        return JsonSerializer.Serialize(exception.ResultObject, exception.ResultObject.GetType());
    }

    private static ICatError Unexpected(string serviceName)
        => CatGeneralErrorDefinitions.UnexpectedResponse.CreateCatError(serviceName);

    /// <summary>Reads the errors of a failed answer. A body that is empty or has another shape gives no errors.</summary>
    private static ICatError[] ReadErrors(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return [];
        }

        try
        {
            var problem = JsonSerializer.Deserialize<CatProblemDetails>(body!);
            return (problem?.CatErrors ?? [])
                .Where(error => !string.IsNullOrEmpty(error.Code) || !string.IsNullOrEmpty(error.Message))
                .Select(error => (ICatError)CatError.Create(
                    error.Code ?? string.Empty,
                    error.Message ?? string.Empty,
                    (error.Arguments ?? []).Select(ToPlainValue).ToList()))
                .ToArray();
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>The serializer reads an argument into a <see cref="JsonElement"/>. This turns it into a plain value.</summary>
    private static object? ToPlainValue(object? value)
    {
        if (value is not JsonElement element)
        {
            return value;
        }

        switch (element.ValueKind)
        {
            case JsonValueKind.String: return element.GetString();
            case JsonValueKind.True: return true;
            case JsonValueKind.False: return false;
            case JsonValueKind.Null:
            case JsonValueKind.Undefined: return null;
            case JsonValueKind.Number:
                return element.TryGetInt64(out var whole) ? whole : element.GetDouble();
            default: return element.GetRawText();
        }
    }
}
