using Cat.FluentWorkflows.Abstractions;
using Cat.Messaging.Abstractions;
using Cat.Responses.Abstractions;
using Cat.Sagas.Abstractions;
using Cat.ServiceRequests.Abstractions;
using Cat.UnitTesting.Responses.NUnit;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Sagas.Tests;

/// <summary>
/// Every wait has its own id, and the request carries it. An answer finds its wait by it, so a late answer never resumes a later wait.
/// </summary>
[TestFixture]
public class WaitIdTests
{
    private ServiceProvider _provider = null!;

    [SetUp]
    public void SetUp() => _provider = SagaTestHost.Create();

    [TearDown]
    public void TearDown() => _provider.Dispose();

    private async Task<CatSagaResult> StartAsync<TWorkflow>() where TWorkflow : ICatWorkflow<OrderState>
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ICatSagaRunner>().StartAsync<TWorkflow, OrderState>(new OrderState());
    }

    private async Task<ICatResponse> HandleAsync<TMessage>(TMessage message) where TMessage : class, ICatServiceRequest
    {
        using var scope = _provider.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ICatServiceRequestHandler<TMessage>>().HandleAsync(message);
    }

    private List<TMessage> SentOf<TMessage>() =>
        _provider.GetRequiredService<CheckingSender>().Sent.Select(s => s.Message).OfType<TMessage>().ToList();

    private async Task<(CatSagaInstance Instance, OrderState State, List<CatSagaWait> Waits)> LoadAsync(Guid id)
    {
        var instance = (await _provider.GetRequiredService<ICatSagaStore>().FindAsync(id))!;
        var serializer = _provider.GetRequiredService<ICatSagaSerializer>();
        var state = (OrderState)serializer.Deserialize(instance.State, typeof(OrderState));
        var waits = string.IsNullOrEmpty(instance.Waits)
            ? []
            : (List<CatSagaWait>)serializer.Deserialize(instance.Waits, typeof(List<CatSagaWait>));
        return (instance, state, waits);
    }

    [Test]
    public async Task Answer_WithTheWaitId_ResumesThatWait()
    {
        var started = await StartAsync<PaymentFlow>();
        var request = SentOf<TakePayment>().Single();

        var response = await HandleAsync(new PaymentTaken { CorrelationId = request.CorrelationId });

        Assert.That(response, CatIs.Succeeded);
        var (instance, state, _) = await LoadAsync(started.InstanceId);
        Assert.That(instance.Status, Is.EqualTo(CatSagaStatus.Completed));
        Assert.That(state.Log, Is.EqualTo(new[] { "started", "confirmed" }));
    }

    [Test]
    public async Task LateAnswer_AfterItsWaitTimedOut_DoesNotResumeTheRetryThatWaitsForTheSameType()
    {
        var started = await StartAsync<RetryPaymentFlow>();
        var firstRequest = SentOf<TakePayment>().Single();
        await HandleAsync(SentOf<CatSagaTimeout>().Single());
        var (_, _, waitsAfterTimeout) = await LoadAsync(started.InstanceId);
        Assert.That(waitsAfterTimeout.Single().StepName, Is.EqualTo("payment-retry"));

        var late = await HandleAsync(new PaymentTaken { CorrelationId = firstRequest.CorrelationId });

        Assert.That(late, CatIs.Succeeded);
        var (instance, state, waits) = await LoadAsync(started.InstanceId);
        Assert.That(instance.Status, Is.EqualTo(CatSagaStatus.Waiting));
        Assert.That(waits.Single().StepName, Is.EqualTo("payment-retry"));
        Assert.That(state.Taken, Is.Null);
        Assert.That(state.Log, Is.Empty);
    }

    [Test]
    public async Task AnswerToTheRetry_WithItsOwnWaitId_CompletesTheSaga()
    {
        var started = await StartAsync<RetryPaymentFlow>();
        await HandleAsync(SentOf<CatSagaTimeout>().Single());
        var retry = SentOf<TakePayment>().Last();

        await HandleAsync(new PaymentTaken { CorrelationId = retry.CorrelationId });

        var (instance, state, _) = await LoadAsync(started.InstanceId);
        Assert.That(instance.Status, Is.EqualTo(CatSagaStatus.Completed));
        Assert.That(state.Taken, Is.Not.Null);
        Assert.That(state.Log, Is.EqualTo(new[] { "done" }));
    }

    [Test]
    public async Task RepeatedAnswer_WithTheWaitId_AfterTheSagaCompleted_IsHarmless()
    {
        var started = await StartAsync<PaymentFlow>();
        var answer = new PaymentTaken { CorrelationId = SentOf<TakePayment>().Single().CorrelationId };
        await HandleAsync(answer);

        var second = await HandleAsync(answer);

        Assert.That(second, CatIs.Succeeded);
        var (instance, state, _) = await LoadAsync(started.InstanceId);
        Assert.That(instance.Version, Is.EqualTo(2));
        Assert.That(state.Log, Is.EqualTo(new[] { "started", "confirmed" }));
    }

    [Test]
    public async Task Answer_WithTheInstanceId_StillResumes_ForARequestSentBeforeTheUpgrade()
    {
        var started = await StartAsync<PaymentFlow>();

        var response = await HandleAsync(new PaymentTaken { CorrelationId = started.InstanceId });

        Assert.That(response, CatIs.Succeeded);
        Assert.That((await LoadAsync(started.InstanceId)).Instance.Status, Is.EqualTo(CatSagaStatus.Completed));
    }

    [Test]
    public async Task ParallelWaits_EveryRequestCarriesTheIdOfItsOwnWait()
    {
        var started = await StartAsync<ParallelWaitsFlow>();
        var (_, _, waits) = await LoadAsync(started.InstanceId);

        var payment = SentOf<TakePayment>().Single();
        var shipping = SentOf<ShipGoods>().Single();

        Assert.That(payment.CorrelationId, Is.EqualTo(waits.Single(w => w.StepName == "payment").WaitId));
        Assert.That(shipping.CorrelationId, Is.EqualTo(waits.Single(w => w.StepName == "shipping").WaitId));
    }

    [Test]
    public async Task ParallelWaits_AnAnswerWithTheIdOfTheOtherWait_IsAConflict()
    {
        var started = await StartAsync<ParallelWaitsFlow>();
        var shipping = SentOf<ShipGoods>().Single();

        var response = await HandleAsync(new PaymentTaken { CorrelationId = shipping.CorrelationId });

        Assert.That(response, CatIs.FailedWith(CatResponseType.Conflict, "CAT-SAG-1003"));
        Assert.That((await LoadAsync(started.InstanceId)).Waits, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ChildSaga_StartedInAStep_LeavesTheParentItsOwnWait()
    {
        var parent = await StartAsync<ParentFlow>();
        var child = StartChildStep.LastChildId;

        var shipping = SentOf<ShipGoods>().Single();
        var payment = SentOf<TakePayment>().Single();
        var store = _provider.GetRequiredService<ICatSagaStore>();
        Assert.That((await store.FindByWaitAsync(shipping.CorrelationId))!.Id, Is.EqualTo(child));
        Assert.That((await store.FindByWaitAsync(payment.CorrelationId))!.Id, Is.EqualTo(parent.InstanceId));

        Assert.That(await HandleAsync(new PaymentTaken { CorrelationId = payment.CorrelationId }), CatIs.Succeeded);
        Assert.That(await HandleAsync(new ShipmentConfirmed { CorrelationId = shipping.CorrelationId }), CatIs.Succeeded);

        var (parentInstance, parentState, _) = await LoadAsync(parent.InstanceId);
        var (childInstance, childState, _) = await LoadAsync(child);
        Assert.That(parentInstance.Status, Is.EqualTo(CatSagaStatus.Completed));
        Assert.That(parentState.Log, Is.EqualTo(new[] { "parent done" }));
        Assert.That(childInstance.Status, Is.EqualTo(CatSagaStatus.Completed));
        Assert.That(childInstance.WorkflowType, Is.EqualTo("orders.child"));
        Assert.That(childState.Log, Is.EqualTo(new[] { "child done" }));
    }
}
