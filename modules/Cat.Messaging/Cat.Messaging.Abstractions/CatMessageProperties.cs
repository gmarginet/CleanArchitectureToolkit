namespace Cat.Messaging.Abstractions;

/// <summary>
/// The names of the properties that the toolkit puts on a message.
/// </summary>
public static class CatMessageProperties
{
    /// <summary>
    /// The property with the token of the sender. The value is <c>Bearer</c>, a space and the token, as in HTTP.
    /// </summary>
    public const string Authorization = "Authorization";

    /// <summary>
    /// The property with the formatting culture of the sender, for numbers and dates, as a culture name such as <c>nl-BE</c>.
    /// The sender takes it from <c>CultureInfo.CurrentCulture</c>, as .NET names it. A message without it comes from a sender on the invariant culture.
    /// Before <c>v1.0.0</c> it held <c>CultureInfo.CurrentUICulture</c>, and a message of such a sender has no <see cref="UICulture"/>.
    /// </summary>
    public const string Culture = "Culture";

    /// <summary>
    /// The property with the language of the sender, as a culture name such as <c>en</c>.
    /// The sender takes it from <c>CultureInfo.CurrentUICulture</c>, as .NET names it. A message without it comes from a sender on the invariant culture,
    /// or from a sender before <c>v1.0.0</c>, whose <see cref="Culture"/> holds the language.
    /// </summary>
    public const string UICulture = "UICulture";
}
