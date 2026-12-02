using Cat.Messaging.Abstractions;
using Cat.ServiceRequests.Abstractions;

namespace Cat.Demo.OrderService.CoreService.Messages;

/// <summary>
/// Asks the payment service to take a payment. Orders sends it from the wait step of the place order saga, and it goes to a queue.
/// The correlation id is the id of the wait of the saga. The payment service copies it into its answer, <see cref="PaymentProcessed"/>.
/// </summary>
public class TakePayment : CatCommandMessage, ICatServiceRequest
{
    /// <summary>The order number. The provider gets it with the charge. The idempotency key is the correlation id.</summary>
    public string OrderNumber { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}
