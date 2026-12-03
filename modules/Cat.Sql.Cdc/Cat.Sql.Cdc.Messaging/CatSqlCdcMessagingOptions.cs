namespace Cat.Sql.Cdc.Messaging;

/// <summary>
/// Which token the messages of the sink carry.
/// </summary>
public enum CatCdcMessageToken
{
    /// <summary>
    /// No token. A receiver with a policy on the message type rejects the message as unauthorized. This is the default.
    /// </summary>
    None,

    /// <summary>
    /// The token of the system, from <c>ICatTokenProvider</c>, taken at the moment of the send.
    /// The host does not start when no <c>ICatTokenProvider</c> is registered.
    /// </summary>
    System
}

/// <summary>
/// The options of the sink of <c>AddCatSqlCdcMessaging</c>.
/// </summary>
public class CatSqlCdcMessagingOptions
{
    /// <summary>
    /// Which token the messages carry. Choose <see cref="CatCdcMessageToken.System"/> when a receiver checks a policy on the message type.
    /// The default is <see cref="CatCdcMessageToken.None"/>.
    /// </summary>
    public CatCdcMessageToken Token { get; set; } = CatCdcMessageToken.None;
}
