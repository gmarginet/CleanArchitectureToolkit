using Cat.Demo.OrderService.Contracts.Models;
using Cat.Demo.OrderService.Contracts.ServiceRequests;
using Cat.Demo.OrderService.CoreService.Commands;
using Cat.Demo.OrderService.CoreService.Events;
using Cat.Demo.OrderService.CoreService.Queries;
using Cat.Demo.OrderService.CoreService.ServiceRequestHandlers;
using Cat.Demo.OrderService.CoreService.Workflows;
using Cat.Demo.OrderService.CoreService.Workflows.Steps;
using Cat.Demo.OrderService.DataModels.Entities;
using Cat.EventAggregators.Abstractions;
using Cat.EventAggregators.Extensions;
using Cat.Demo.OrderService.CoreService.Messages;
using Cat.FluentWorkflows.Commands.Extensions;
using Cat.FluentWorkflows.Extensions;
using Cat.Messaging.Abstractions;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.Sagas.Abstractions;
using Cat.Sagas.Extensions;
using Cat.UnitTesting.Commands;
using Cat.UnitTesting.Messaging;
using Cat.UnitTesting.Queries;
using Cat.UnitTesting.EventAggregators;
using Cat.UnitTesting.Responses.NUnit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Cat.Demo.OrderService.CoreService.Tests;

[TestFixture]
public class ServiceRequestHandlerTests
{
    private FakeQueryProcessor _queryProcessor = null!;
    private FakeCommandProcessor _commandProcessor = null!;
    private FakeUser _currentUser = null!;
    private ICatEventAggregator _eventAggregator = null!;
    private RecordingSubscriber<IOrderEvent> _events = null!;
    private FakeMessageSender _sender = null!;

    [SetUp]
    public void SetUp()
    {
        _sender = new FakeMessageSender();
        _queryProcessor = new FakeQueryProcessor();
        _commandProcessor = new FakeCommandProcessor().Apply();
        _currentUser = new FakeUser();

        var services = new ServiceCollection();
        services.AddCatEventAggregatorsModule();
        _eventAggregator = services.BuildServiceProvider().GetRequiredService<ICatEventAggregator>();
        _events = new RecordingSubscriber<IOrderEvent>();
        _eventAggregator.Subscribe(_events);
    }

    private static Order NewOrder(string statusCode = OrderStatuses.PendingCode) => new()
    {
        Id = Guid.NewGuid(),
        OrderNumber = "20261105-0007",
        PlacedAt = new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc),
        Total = 25m,
        OrderStatus = new OrderStatus { Code = statusCode },
        Lines = [new OrderLine { BookId = Guid.NewGuid(), Quantity = 2, UnitPrice = 12.5m }]
    };

    private static OrderSummaryRow NewSummaryRow(string statusCode) => new()
    {
        Id = Guid.NewGuid(),
        OrderNumber = "20261105-0007",
        Status = statusCode,
        PlacedAt = new DateTime(2026, 11, 5, 10, 0, 0, DateTimeKind.Utc),
        Total = 25m
    };

    #region OrderGet

    [Test]
    public async Task OrderGet_ShouldMapTheOrderAndFilterOnTheCurrentUser()
    {
        var order = NewOrder();
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.Ok(order));
        var handler = new OrderGetRequestHandler(_queryProcessor, _currentUser);

        var response = await handler.HandleAsync(new OrderGetRequest(order.Id));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.Succeeded);
            Assert.That(response.Value!.OrderNumber, Is.EqualTo("20261105-0007"));
            Assert.That(response.Value!.Status, Is.EqualTo(OrderStatuses.PendingCode));
            Assert.That(response.Value!.Total, Is.EqualTo(25m));
            Assert.That(response.Value!.Lines.Single().UnitPrice, Is.EqualTo(12.5m));
            Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new OrderGetQuery(order.Id, "alice")));
        }
    }

    [TestCase(OrderStatuses.PendingCode, true)]
    [TestCase(OrderStatuses.ConfirmedCode, true)]
    [TestCase(OrderStatuses.ShippedCode, false)]
    [TestCase(OrderStatuses.CancelledCode, false)]
    public async Task OrderGet_ShouldTellWhetherTheOrderCanBeCancelled(string statusCode, bool canCancel)
    {
        var order = NewOrder(statusCode);
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.Ok(order));
        var handler = new OrderGetRequestHandler(_queryProcessor, _currentUser);

        var response = await handler.HandleAsync(new OrderGetRequest(order.Id));

        Assert.That(response.Value!.CanCancel, Is.EqualTo(canCancel));
    }

    [Test]
    public async Task OrderGet_AsAdmin_ShouldNotFilterOnTheUser()
    {
        _currentUser.IsAdmin = true;
        var order = NewOrder();
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.Ok(order));
        var handler = new OrderGetRequestHandler(_queryProcessor, _currentUser);

        await handler.HandleAsync(new OrderGetRequest(order.Id));

        Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new OrderGetQuery(order.Id, null)));
    }

    [Test]
    public async Task OrderGet_WhenTheOrderBelongsToSomeoneElse_ShouldPassNotFoundOn()
    {
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.NotFound<Order>());
        var handler = new OrderGetRequestHandler(_queryProcessor, _currentUser);

        var response = await handler.HandleAsync(new OrderGetRequest(Guid.NewGuid()));

        Assert.That(response, CatIs.FailedWith(CatResponseType.NotFound));
    }

    [Test]
    public async Task OrderGet_WhenNotAuthenticated_ShouldReturnUnauthorized()
    {
        _currentUser.IsAuthenticated = false;
        var handler = new OrderGetRequestHandler(_queryProcessor, _currentUser);

        var response = await handler.HandleAsync(new OrderGetRequest(Guid.NewGuid()));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.FailedWith(CatResponseType.Unauthorized));
            Assert.That(_queryProcessor.Queries, Is.Empty);
        }
    }

    #endregion OrderGet

    #region OrderGetList

    [Test]
    public async Task OrderGetList_ShouldMapTheSummariesAndFilterOnTheCurrentUser()
    {
        _queryProcessor.Respond<OrderGetListQuery, IList<OrderSummaryRow>>(CatResponse.Ok<IList<OrderSummaryRow>>(
        [
            NewSummaryRow(OrderStatuses.PendingCode),
            NewSummaryRow(OrderStatuses.ConfirmedCode)
        ]));
        var handler = new OrderGetListRequestHandler(_queryProcessor, _currentUser);

        var response = await handler.HandleAsync(new OrderGetListRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.Value!.Select(x => x.Status), Is.EqualTo(new[] { OrderStatuses.PendingCode, OrderStatuses.ConfirmedCode }));
            Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new OrderGetListQuery("alice")));
        }
    }

    [Test]
    public async Task OrderGetList_AsAdmin_ShouldAskForAllOrders()
    {
        _currentUser.IsAdmin = true;
        _queryProcessor.Respond<OrderGetListQuery, IList<OrderSummaryRow>>(CatResponse.Ok<IList<OrderSummaryRow>>([]));
        var handler = new OrderGetListRequestHandler(_queryProcessor, _currentUser);

        await handler.HandleAsync(new OrderGetListRequest());

        Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new OrderGetListQuery(null)));
    }

    #endregion OrderGetList

    #region CancelOrder

    [Test]
    public async Task CancelOrder_ShouldPublishTheCancelledEvent()
    {
        var order = NewOrder(OrderStatuses.ConfirmedCode);
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.Ok(order));
        var handler = new CancelOrderRequestHandler(_queryProcessor, _eventAggregator, _currentUser);

        var response = await handler.HandleAsync(new CancelOrderRequest(order.Id));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.Succeeded);
            Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new OrderGetQuery(order.Id, "alice")));
            Assert.That(_events.Events.Single(), Is.EqualTo(new OrderCancelledEvent(order.Id, order.OrderNumber, OrderCancelReasons.CancelledByUser)));
        }
    }

    [Test]
    public async Task CancelOrder_WhenPending_ShouldPublishTheCancelledEvent()
    {
        var order = NewOrder(OrderStatuses.PendingCode);
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.Ok(order));
        var handler = new CancelOrderRequestHandler(_queryProcessor, _eventAggregator, _currentUser);

        var response = await handler.HandleAsync(new CancelOrderRequest(order.Id));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.Succeeded);
            Assert.That(_events.Events.Single(), Is.EqualTo(new OrderCancelledEvent(order.Id, order.OrderNumber, OrderCancelReasons.CancelledByUser)));
        }
    }

    [TestCase(OrderStatuses.CancelledCode)]
    [TestCase(OrderStatuses.ShippedCode)]
    public async Task CancelOrder_WhenCancelledOrShipped_ShouldReturnConflict(string statusCode)
    {
        var order = NewOrder(statusCode);
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.Ok(order));
        var handler = new CancelOrderRequestHandler(_queryProcessor, _eventAggregator, _currentUser);

        var response = await handler.HandleAsync(new CancelOrderRequest(order.Id));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.FailedWith(CatResponseType.Conflict));
            Assert.That(response.ErrorList.Single().Code, Is.EqualTo(OrderErrorDefinitions.CannotCancel.Code));
            Assert.That(_events.Events, Is.Empty);
        }
    }

    [Test]
    public async Task CancelOrder_WhenTheOrderBelongsToSomeoneElse_ShouldReturnNotFoundAndPublishNothing()
    {
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.NotFound<Order>());
        var handler = new CancelOrderRequestHandler(_queryProcessor, _eventAggregator, _currentUser);

        var response = await handler.HandleAsync(new CancelOrderRequest(Guid.NewGuid()));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.FailedWith(CatResponseType.NotFound));
            Assert.That(_events.Events, Is.Empty);
        }
    }

    #endregion CancelOrder

    #region CleanUpOrderCounters

    [Test]
    public async Task CleanUpOrderCounters_ShouldSendTheCommand()
    {
        var handler = new CleanUpOrderCountersRequestHandler(_commandProcessor);

        var response = await handler.HandleAsync(new CleanUpOrderCountersRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.NoContent));
            Assert.That(_commandProcessor.Of<OrderCountersCleanUpCommand>().Count(), Is.EqualTo(1));
        }
    }

    [Test]
    public async Task CleanUpOrderCounters_WhenTheCommandFails_ShouldPassTheFailureOn()
    {
        _commandProcessor.Respond<OrderCountersCleanUpCommand>(CatResponse.InternalServerError());
        var handler = new CleanUpOrderCountersRequestHandler(_commandProcessor);

        var response = await handler.HandleAsync(new CleanUpOrderCountersRequest());

        Assert.That(response, CatIs.Failed);
    }

    #endregion CleanUpOrderCounters

    #region CleanUpInbox

    [Test]
    public async Task CleanUpInbox_ShouldSendTheCommandWithTheRetentionLimit()
    {
        var now = new DateTimeOffset(2026, 11, 19, 0, 10, 0, TimeSpan.Zero);
        var handler = new CleanUpInboxRequestHandler(_commandProcessor, new FixedTimeProvider(now));

        var response = await handler.HandleAsync(new CleanUpInboxRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.NoContent));
            Assert.That(_commandProcessor.Of<InboxCleanUpCommand>().Single().HandledBefore, Is.EqualTo(now - CleanUpInboxRequestHandler.Retention));
        }
    }

    [Test]
    public async Task CleanUpInbox_WhenTheCommandFails_ShouldPassTheFailureOn()
    {
        _commandProcessor.Respond<InboxCleanUpCommand>(CatResponse.InternalServerError());
        var handler = new CleanUpInboxRequestHandler(_commandProcessor, TimeProvider.System);

        var response = await handler.HandleAsync(new CleanUpInboxRequest());

        Assert.That(response, CatIs.Failed);
    }

    #endregion CleanUpInbox

    #region CleanUpOutbox

    [Test]
    public async Task CleanUpOutbox_ShouldSendTheCommandWithTheRetentionLimit()
    {
        var now = new DateTimeOffset(2026, 11, 19, 0, 15, 0, TimeSpan.Zero);
        var handler = new CleanUpOutboxRequestHandler(_commandProcessor, new FixedTimeProvider(now));

        var response = await handler.HandleAsync(new CleanUpOutboxRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.NoContent));
            Assert.That(_commandProcessor.Of<OutboxCleanUpCommand>().Single().SentBefore, Is.EqualTo(now - CleanUpOutboxRequestHandler.Retention));
        }
    }

    [Test]
    public async Task CleanUpOutbox_WhenTheCommandFails_ShouldPassTheFailureOn()
    {
        _commandProcessor.Respond<OutboxCleanUpCommand>(CatResponse.InternalServerError());
        var handler = new CleanUpOutboxRequestHandler(_commandProcessor, TimeProvider.System);

        var response = await handler.HandleAsync(new CleanUpOutboxRequest());

        Assert.That(response, CatIs.Failed);
    }

    #endregion CleanUpOutbox

    #region CleanUpJobRuns

    [Test]
    public async Task CleanUpJobRuns_ShouldSendTheCommandWithTheRetentionLimit()
    {
        var now = new DateTimeOffset(2026, 11, 19, 0, 20, 0, TimeSpan.Zero);
        var handler = new CleanUpJobRunsRequestHandler(_commandProcessor, new FixedTimeProvider(now));

        var response = await handler.HandleAsync(new CleanUpJobRunsRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.NoContent));
            Assert.That(_commandProcessor.Of<JobRunCleanUpCommand>().Single().DueBefore, Is.EqualTo(now - CleanUpJobRunsRequestHandler.Retention));
        }
    }

    [Test]
    public async Task CleanUpJobRuns_WhenTheCommandFails_ShouldPassTheFailureOn()
    {
        _commandProcessor.Respond<JobRunCleanUpCommand>(CatResponse.InternalServerError());
        var handler = new CleanUpJobRunsRequestHandler(_commandProcessor, TimeProvider.System);

        var response = await handler.HandleAsync(new CleanUpJobRunsRequest());

        Assert.That(response, CatIs.Failed);
    }

    #endregion CleanUpJobRuns

    #region CancelStuckOrders

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Test]
    public async Task CancelStuckOrders_ShouldAskForOrdersPlacedBeforeTheLimitAndCancelEachOne()
    {
        var now = new DateTimeOffset(2026, 11, 13, 12, 0, 0, TimeSpan.Zero);
        var first = NewOrder();
        var second = NewOrder();
        _queryProcessor.Respond<StuckOrderGetListQuery, IList<Order>>(CatResponse.Ok<IList<Order>>([first, second]));
        var handler = new CancelStuckOrdersRequestHandler(_queryProcessor, _eventAggregator, new FixedTimeProvider(now));

        var response = await handler.HandleAsync(new CancelStuckOrdersRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.NoContent));
            Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new StuckOrderGetListQuery(now.UtcDateTime.AddMinutes(-15))));
            Assert.That(_events.Events.OfType<OrderCancelledEvent>().Select(x => x.OrderId), Is.EqualTo(new[] { first.Id, second.Id }));
            Assert.That(_events.Events.OfType<OrderCancelledEvent>().All(x => x.Reason == OrderCancelReasons.PendingTooLong), Is.True);
        }
    }

    [Test]
    public async Task CancelStuckOrders_WithoutStuckOrders_ShouldPublishNothing()
    {
        _queryProcessor.Respond<StuckOrderGetListQuery, IList<Order>>(CatResponse.Ok<IList<Order>>([]));
        var handler = new CancelStuckOrdersRequestHandler(_queryProcessor, _eventAggregator, TimeProvider.System);

        var response = await handler.HandleAsync(new CancelStuckOrdersRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.Succeeded);
            Assert.That(_events.Events, Is.Empty);
        }
    }

    [Test]
    public async Task CancelStuckOrders_WhenTheQueryFails_ShouldPassTheFailureOn()
    {
        _queryProcessor.Respond<StuckOrderGetListQuery, IList<Order>>(CatResponse.InternalServerError<IList<Order>>());
        var handler = new CancelStuckOrdersRequestHandler(_queryProcessor, _eventAggregator, TimeProvider.System);

        var response = await handler.HandleAsync(new CancelStuckOrdersRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.Failed);
            Assert.That(_events.Events, Is.Empty);
        }
    }

    #endregion CancelStuckOrders

    #region ShipConfirmedOrders

    [Test]
    public async Task ShipConfirmedOrders_ShouldAskForOrdersConfirmedBeforeTheLimitAndShipEachOne()
    {
        var now = new DateTimeOffset(2026, 11, 13, 12, 0, 0, TimeSpan.Zero);
        var first = NewOrder(OrderStatuses.ConfirmedCode);
        var second = NewOrder(OrderStatuses.ConfirmedCode);
        _queryProcessor.Respond<ShippableOrderGetListQuery, IList<Order>>(CatResponse.Ok<IList<Order>>([first, second]));
        var handler = new ShipConfirmedOrdersRequestHandler(_queryProcessor, _commandProcessor, new FixedTimeProvider(now));

        var response = await handler.HandleAsync(new ShipConfirmedOrdersRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.NoContent));
            Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new ShippableOrderGetListQuery(now.UtcDateTime.AddMinutes(-5))));
            Assert.That(
                _commandProcessor.Of<OrderSetStatusCommand>(),
                Is.EqualTo(new[]
                {
                    new OrderSetStatusCommand(first.Id, OrderStatuses.ShippedCode),
                    new OrderSetStatusCommand(second.Id, OrderStatuses.ShippedCode)
                }));
        }
    }

    [Test]
    public async Task ShipConfirmedOrders_WithoutShippableOrders_ShouldSendNoCommand()
    {
        _queryProcessor.Respond<ShippableOrderGetListQuery, IList<Order>>(CatResponse.Ok<IList<Order>>([]));
        var handler = new ShipConfirmedOrdersRequestHandler(_queryProcessor, _commandProcessor, TimeProvider.System);

        var response = await handler.HandleAsync(new ShipConfirmedOrdersRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.Succeeded);
            Assert.That(_commandProcessor.Of<OrderSetStatusCommand>(), Is.Empty);
        }
    }

    [Test]
    public async Task ShipConfirmedOrders_WhenTheQueryFails_ShouldPassTheFailureOn()
    {
        _queryProcessor.Respond<ShippableOrderGetListQuery, IList<Order>>(CatResponse.InternalServerError<IList<Order>>());
        var handler = new ShipConfirmedOrdersRequestHandler(_queryProcessor, _commandProcessor, TimeProvider.System);

        var response = await handler.HandleAsync(new ShipConfirmedOrdersRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.Failed);
            Assert.That(_commandProcessor.Of<OrderSetStatusCommand>(), Is.Empty);
        }
    }

    [Test]
    public async Task ShipConfirmedOrders_WhenACommandFails_ShouldPassTheFailureOn()
    {
        _queryProcessor.Respond<ShippableOrderGetListQuery, IList<Order>>(CatResponse.Ok<IList<Order>>([NewOrder(OrderStatuses.ConfirmedCode)]));
        _commandProcessor.Respond<OrderSetStatusCommand>(CatResponse.InternalServerError());
        var handler = new ShipConfirmedOrdersRequestHandler(_queryProcessor, _commandProcessor, TimeProvider.System);

        var response = await handler.HandleAsync(new ShipConfirmedOrdersRequest());

        Assert.That(response, CatIs.Failed);
    }

    #endregion ShipConfirmedOrders

    #region PlaceOrder

    private PlaceOrderRequestHandler NewPlaceOrderHandler(ServiceProvider provider) => new(
        provider.CreateScope().ServiceProvider.GetRequiredService<ICatSagaRunner>(),
        _queryProcessor,
        _eventAggregator,
        _currentUser,
        _currentUser,
        TimeProvider.System);

    private ServiceProvider NewWorkflowProvider(FakeStockReservation? stock = null)
    {
        var services = new ServiceCollection();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddCatFluentWorkflowsModule();
        services.AddCatBuildInCommandWorkflowStep();
        services.AddCatFluentWorkflowsFlows(typeof(PlaceOrderWorkflow));
        services.AddCatFluentWorkflowsSteps(typeof(PriceLinesStep));
        services.AddCatSagasModule("Cat.Demo.OrderService.SagaTimeout");
        services.AddCatSagasInMemoryStore();
        services.AddCatSaga<PlaceOrderWorkflow, PlaceOrderState>();
        services.AddSingleton(new PlaceOrderOptions());
        services.AddSingleton<ICatMessageSender>(_sender);
        services.AddSingleton(_eventAggregator);
        services.AddSingleton<Cat.Commands.Abstractions.ICatCommandProcessor>(_commandProcessor);
        services.AddSingleton<Abstractions.IPriceProvider>(new FakePriceProvider());
        services.AddSingleton<Abstractions.IStockReservation>(stock ?? new FakeStockReservation());
        return services.BuildServiceProvider();
    }

    private static PlaceOrderRequest NewPlaceOrderRequest() => new(new PlaceOrderModel
    {
        Lines = [new PlaceOrderLineModel { BookId = Guid.NewGuid(), Quantity = 2 }]
    });

    [Test]
    public async Task PlaceOrder_ShouldStartTheSagaAndReturnThePendingOrderAsAccepted()
    {
        var order = NewOrder();
        _queryProcessor.Respond<OrderGetQuery, Order>(CatResponse.Ok(order));
        using var provider = NewWorkflowProvider();
        var handler = NewPlaceOrderHandler(provider);

        var response = await handler.HandleAsync(NewPlaceOrderRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.Accepted));
            Assert.That(response.Value!.Status, Is.EqualTo(OrderStatuses.PendingCode));
            Assert.That(_queryProcessor.Queries.Single(), Is.EqualTo(new OrderGetQuery(_commandProcessor.Of<OrderCreateCommand>().Single().OrderId, "alice")));
            Assert.That(_sender.Of<TakePayment>().Count(), Is.EqualTo(1));
            Assert.That(_events.Events, Is.Empty);
        }
    }

    [Test]
    public async Task PlaceOrder_WhenTheWorkflowFails_ShouldReturnBadRequestWithItsErrors()
    {
        using var provider = NewWorkflowProvider(stock: new FakeStockReservation { OutOfStock = true });
        var handler = NewPlaceOrderHandler(provider);

        var response = await handler.HandleAsync(NewPlaceOrderRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.FailedWith(CatResponseType.BadRequest));
            Assert.That(response.ErrorList.Single().Code, Is.EqualTo(OrderErrorDefinitions.OutOfStock.Code));
            Assert.That(_queryProcessor.Queries, Is.Empty);
        }
    }

    [Test]
    public async Task PlaceOrder_WhenNotAuthenticated_ShouldReturnUnauthorizedWithoutRunningTheWorkflow()
    {
        _currentUser.IsAuthenticated = false;
        using var provider = NewWorkflowProvider();
        var handler = NewPlaceOrderHandler(provider);

        var response = await handler.HandleAsync(NewPlaceOrderRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.FailedWith(CatResponseType.Unauthorized));
            Assert.That(_commandProcessor.Commands, Is.Empty);
        }
    }

    [Test]
    public async Task PlaceOrder_WhenTheCallerGivesUpAfterTheOrderIsCreated_ShouldCancelTheOrderAndRethrow()
    {
        using var caller = new CancellationTokenSource();
        using var provider = NewWorkflowProvider(stock: new FakeStockReservation { CancelCallerOnReserve = caller });
        var handler = NewPlaceOrderHandler(provider);

        await Assert.ThrowsAsync<OperationCanceledException>(() => handler.HandleAsync(NewPlaceOrderRequest(), caller.Token));

        var cancelled = _events.Events.Single();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(cancelled, Is.TypeOf<OrderCancelledEvent>());
            Assert.That(((OrderCancelledEvent)cancelled).Reason, Is.EqualTo(OrderCancelReasons.RequestCancelled));
            Assert.That(((OrderCancelledEvent)cancelled).OrderId, Is.EqualTo(_commandProcessor.Of<OrderCreateCommand>().Single().OrderId));
        }
    }

    #endregion PlaceOrder
}
