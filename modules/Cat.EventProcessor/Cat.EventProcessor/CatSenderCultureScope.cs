using System;
using System.Globalization;
using Cat.EventProcessor.Abstractions;
using Cat.Messaging.Abstractions;

namespace Cat.EventProcessor;

/// <summary>
/// Sets the culture of the sender for the handling of one message and puts the old culture back when it ends.
/// </summary>
internal sealed class CatSenderCultureScope : IDisposable
{
    private readonly CultureInfo? _previousCulture;
    private readonly CultureInfo? _previousUICulture;

    private CatSenderCultureScope(CultureInfo previousCulture, CultureInfo previousUICulture)
    {
        _previousCulture = previousCulture;
        _previousUICulture = previousUICulture;
    }

    private CatSenderCultureScope()
    {
    }

    /// <summary>
    /// Starts the scope. It does nothing when the service did not turn the option on, or when the message has no usable culture.
    /// <c>CurrentCulture</c> comes from <see cref="CatMessageProperties.Culture"/> and <c>CurrentUICulture</c> from
    /// <see cref="CatMessageProperties.UICulture"/>. A message without <see cref="CatMessageProperties.UICulture"/> comes from a sender
    /// before <c>v1.0.0</c>, whose <see cref="CatMessageProperties.Culture"/> held the language, so both cultures come from it.
    /// A culture that is missing or that .NET does not know keeps the default of the service.
    /// </summary>
    /// <param name="enabled">True when the service applies the culture of the sender.</param>
    /// <param name="message">The incoming message.</param>
    /// <returns>A scope to dispose when the handling ends.</returns>
    public static IDisposable Begin(bool enabled, CatIncomingMessage message)
    {
        if (!enabled)
        {
            return new CatSenderCultureScope();
        }

        var culture = Find(message, CatMessageProperties.Culture);
        var uiCulture = message.Properties.ContainsKey(CatMessageProperties.UICulture)
            ? Find(message, CatMessageProperties.UICulture)
            : culture;

        if (culture == null && uiCulture == null)
        {
            return new CatSenderCultureScope();
        }

        var scope = new CatSenderCultureScope(CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        if (culture != null)
        {
            CultureInfo.CurrentCulture = culture;
        }

        if (uiCulture != null)
        {
            CultureInfo.CurrentUICulture = uiCulture;
        }

        return scope;
    }

    private static CultureInfo? Find(CatIncomingMessage message, string property)
    {
        if (!message.Properties.TryGetValue(property, out var name) || string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        try
        {
            return CultureInfo.GetCultureInfo(name);
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_previousCulture != null && _previousUICulture != null)
        {
            CultureInfo.CurrentCulture = _previousCulture;
            CultureInfo.CurrentUICulture = _previousUICulture;
        }
    }
}
