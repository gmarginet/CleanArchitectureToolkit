namespace Cat.EventProcessor.Authorization;

/// <summary>
/// The settings of the authorization of messages.
/// </summary>
public class CatMessageAuthorizationOptions
{
    /// <summary>
    /// The JWT bearer scheme whose options validate the token of a message. The default is <c>Bearer</c>.
    /// The service registers that scheme, also when it has no HTTP authentication. The start stops when its options have
    /// no authority, no metadata address, no configuration and no signing key, because every token would fail.
    /// </summary>
    public string AuthenticationScheme { get; set; } = "Bearer";

    /// <summary>
    /// How long after its expiry the token of a scheduled message is still accepted. The default is 7 days.
    /// The token of a scheduled message is made when it is sent and has expired when the bus delivers it, so its lifetime is checked
    /// against this limit, counted from the arrival of the message. A copy of an old token, scheduled again by someone with the send right,
    /// is refused once it is older than the limit. Keep the timeout of a saga below it, because the timeout is a scheduled message.
    /// </summary>
    public TimeSpan MaxScheduleDelay { get; set; } = TimeSpan.FromDays(7);

    /// <summary>
    /// When true, the receiver denies a message type that has no policy and no rule. The default is false, so a service keeps working
    /// while its message types get their rules. The listener logs the message types without a rule at startup either way.
    /// A message type that is open on purpose sets <see cref="Cat.EventProcessor.Abstractions.CatReceiveOptions.AllowAnonymous"/>.
    /// </summary>
    public bool DenyMessagesWithoutPolicy { get; set; }
}
