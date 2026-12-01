using System;
using System.Collections.Generic;
using System.Linq;
using Cat.EventProcessor.Abstractions;
using Cat.Responses.Abstractions;

namespace Cat.EventProcessor;

/// <summary>
/// Turns the response of a handler into an action on the message.
/// A succeeded response completes the message. <c>InternalServerError</c> abandons it, so the bus delivers it again.
/// Every other failure dead letters it at once, because trying again gives the same answer.
/// The settings of the message type can override the table per response type.
/// </summary>
internal static class CatFailureTable
{
    /// <summary>
    /// Decides what to do with the message.
    /// </summary>
    /// <param name="response">The response of the handler.</param>
    /// <param name="options">The settings of the message type, with the overrides.</param>
    /// <returns>What to do with the message, and why.</returns>
    public static CatSettlementResult Settle(ICatResponse response, CatReceiveOptions options)
    {
        if (response.IsSucceeded)
        {
            return new CatSettlementResult(CatSettlement.Complete);
        }

        var responseTypeName = response.Type.GetType().Name;
        var settlement = FindOverride(options, responseTypeName) ?? DefaultFor(response.Type);

        var codes = string.Join(", ", response.ErrorList.Select(error => error.Code));
        var messages = string.Join(" | ", response.ErrorList.Select(error => $"{error.Code}: {error.Message}"));

        return settlement == CatSettlement.Complete
            ? new CatSettlementResult(CatSettlement.Complete)
            : new CatSettlementResult(settlement, string.IsNullOrEmpty(codes) ? responseTypeName : codes, messages);
    }

    /// <summary>
    /// Finds the override of a response type, in any casing. It searches the keys itself, because the dictionary can come
    /// from code with a comparer that respects the casing, while the keys of the configuration ignore it.
    /// </summary>
    private static CatSettlement? FindOverride(CatReceiveOptions options, string responseTypeName)
    {
        foreach (var pair in options.FailureOverrides)
        {
            if (string.Equals(pair.Key, responseTypeName, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
    }

    /// <summary>
    /// Gives the keys of the overrides that name no failure type of the toolkit, such as a typo or a success type.
    /// They are ignored, unless a key names a failure type of the developer.
    /// </summary>
    /// <param name="options">The settings of one message type.</param>
    /// <returns>The keys that name no known failure type.</returns>
    public static IReadOnlyList<string> UnknownOverrideKeys(CatReceiveOptions options)
    {
        return options.FailureOverrides.Keys
            .Where(key => !KnownFailureNames.Contains(key, StringComparer.OrdinalIgnoreCase))
            .ToList();
    }

    private static readonly string[] KnownFailureNames = typeof(CatResponseType.Failed)
        .GetNestedTypes(System.Reflection.BindingFlags.Public)
        .Where(type => typeof(CatResponseType.Failed).IsAssignableFrom(type))
        .Select(type => type.Name)
        .ToArray();

    private static CatSettlement DefaultFor(CatResponseType type)
    {
        return type is CatResponseType.Failed.InternalServerError ? CatSettlement.Abandon : CatSettlement.DeadLetter;
    }
}
