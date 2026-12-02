using System.Diagnostics.Metrics;
using Cat.FluentWorkflows.Abstractions;
using Cat.Messaging.Abstractions;
using Cat.Messaging.Extensions;
using Cat.Sagas.Abstractions;
using Cat.Sagas.Extensions;
using Cat.ServiceRequests.Abstractions;
using Cat.UnitTesting.Responses.NUnit;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Sagas.Tests;

[TestFixture]
public class TimeoutQueueNameTests
{
    [Test]
    public void TheTimeout_GetsTheQueueNameOfTheService_AndOtherMessagesKeepTheirName()
    {
        var services = new ServiceCollection();
        services.AddCatMessagingModule();
        services.AddCatSagasModule("Orders.SagaTimeout");
        using var provider = services.BuildServiceProvider();

        var resolver = provider.GetRequiredService<ICatMessageNameResolver>();

        Assert.That(resolver.GetName(typeof(CatSagaTimeout)), Is.EqualTo("Orders.SagaTimeout"));
        Assert.That(resolver.GetKind(typeof(CatSagaTimeout)), Is.EqualTo(CatMessageKind.Command));
        Assert.That(resolver.RequiresSession(typeof(CatSagaTimeout)), Is.False);
        Assert.That(resolver.GetName(typeof(TakePayment)), Is.EqualTo(typeof(TakePayment).FullName));
    }

    [Test]
    public void TwoServices_GetTwoTimeoutQueues()
    {
        string NameIn(string queue)
        {
            var services = new ServiceCollection();
            services.AddCatMessagingModule();
            services.AddCatSagasModule(queue);
            using var provider = services.BuildServiceProvider();
            return provider.GetRequiredService<ICatMessageNameResolver>().GetName(typeof(CatSagaTimeout));
        }

        Assert.That(NameIn("Orders.SagaTimeout"), Is.Not.EqualTo(NameIn("Billing.SagaTimeout")));
    }

    [Test]
    public void TheMessagingModuleRegisteredAfterTheSagas_GivesAClearErrorAtTheFirstName()
    {
        var services = new ServiceCollection();
        services.AddCatSagasModule("Orders.SagaTimeout");
        services.AddCatMessagingModule();
        using var provider = services.BuildServiceProvider();
        var resolver = provider.GetRequiredService<ICatMessageNameResolver>();

        var error = Assert.Throws<InvalidOperationException>(() => resolver.GetName(typeof(TakePayment)));

        Assert.That(error!.Message, Does.Contain("AddCatMessagingModule before AddCatSagasModule"));
    }

    [TestCase("")]
    [TestCase("  ")]
    public void AnEmptyQueueName_IsRefused(string name)
    {
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddCatSagasModule(name));
    }
}

[TestFixture]
public class StoredNamesAndErrorsTests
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

    private async Task AnswerAsync(PaymentTaken answer)
    {
        using var scope = _provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ICatServiceRequestHandler<PaymentTaken>>().HandleAsync(answer);
    }

    [Test]
    public async Task AFailedSaga_KeepsItsErrorsWithTheArgumentsFilledIn()
    {
        var started = await StartAsync<FailAfterAnswerFlow>();

        await AnswerAsync(new PaymentTaken { CorrelationId = started.InstanceId });

        var instance = (await _provider.GetRequiredService<ICatSagaStore>().FindAsync(started.InstanceId))!;
        Assert.That(instance.Status, Is.EqualTo(CatSagaStatus.Failed));
        Assert.That(instance.Errors, Does.Contain("\"code\":\"TST-1\""));
        Assert.That(instance.Errors, Does.Contain("The stock of apples is gone."));
    }

    [Test]
    public async Task ACompletedSaga_HasNoErrors()
    {
        var started = await StartAsync<PaymentFlow>();

        await AnswerAsync(new PaymentTaken { CorrelationId = started.InstanceId });

        Assert.That((await _provider.GetRequiredService<ICatSagaStore>().FindAsync(started.InstanceId))!.Errors, Is.Null);
    }

    [Test]
    public async Task AnAnswerTypeStoredInTheOldForm_WithAnAssemblyVersion_IsStillFound()
    {
        // Two parallel waits make the dispatcher find the wait by the stored answer type.
        var started = await StartAsync<ParallelWaitsFlow>();
        var store = _provider.GetRequiredService<ICatSagaStore>();
        var serializer = _provider.GetRequiredService<ICatSagaSerializer>();
        var instance = (await store.FindAsync(started.InstanceId))!;
        var waits = (List<CatSagaWait>)serializer.Deserialize(instance.Waits!, typeof(List<CatSagaWait>));
        foreach (var wait in waits)
        {
            // An older build wrote the version, and a rollback can bring a lower one.
            var type = CatSagaTypeNames.Find(wait.AnswerType, throwOnError: true)!;
            wait.AnswerType = $"{type.FullName}, {type.Assembly.GetName().Name}, Version=0.0.0.1, Culture=neutral, PublicKeyToken=null";
        }

        instance.Waits = serializer.Serialize(waits, typeof(List<CatSagaWait>));
        await store.UpdateAsync(instance);

        await AnswerAsync(new PaymentTaken { CorrelationId = started.InstanceId });

        var after = (await store.FindAsync(started.InstanceId))!;
        var left = (List<CatSagaWait>)serializer.Deserialize(after.Waits!, typeof(List<CatSagaWait>));
        Assert.That(left.Single().StepName, Is.EqualTo("shipping"));
    }

    [Test]
    public void ATypeName_IsWrittenWithoutTheVersion()
    {
        Assert.That(CatSagaTypeNames.Of(typeof(PaymentTaken)), Does.Not.Contain("Version="));
        Assert.That(CatSagaTypeNames.Find(CatSagaTypeNames.Of(typeof(PaymentTaken)), throwOnError: true), Is.EqualTo(typeof(PaymentTaken)));
    }

    [Test]
    public void ALoopStateTypeWithAnotherVersion_IsStillRead()
    {
        var name = $"{typeof(OrderState).FullName}, {typeof(OrderState).Assembly.GetName().Name}, Version=9.9.9.9, Culture=neutral, PublicKeyToken=null";
        var checkpoint = new CatWorkflowCheckpoint
        {
            Frame = new CatCheckpointFrame { LoopState = new OrderState { Shipped = true }, LoopStateType = name }
        };
        var serializer = _provider.GetRequiredService<ICatSagaSerializer>();

        var read = (CatWorkflowCheckpoint)serializer.Deserialize(serializer.Serialize(checkpoint, typeof(CatWorkflowCheckpoint)), typeof(CatWorkflowCheckpoint));

        Assert.That(read.Frame!.LoopState, Is.TypeOf<OrderState>());
        Assert.That(((OrderState)read.Frame.LoopState!).Shipped, Is.True);
    }

    [Test]
    public async Task ASagaWithAName_StoresTheNameAndNotTheClass()
    {
        using var scope = _provider.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<ICatSagaRunner>().StartAsync<ChildFlow, OrderState>(new OrderState());

        var instance = (await _provider.GetRequiredService<ICatSagaStore>().FindAsync(result.InstanceId))!;
        Assert.That(instance.WorkflowType, Is.EqualTo("orders.child"));
    }
}

[TestFixture]
public class MaintenanceAndMetricsTests
{
    private ServiceProvider _provider = null!;

    [SetUp]
    public void SetUp() => _provider = SagaTestHost.Create();

    [TearDown]
    public void TearDown() => _provider.Dispose();

    private static CatSagaInstance Saga(CatSagaStatus status, DateTimeOffset updatedAt, Guid? waitId = null) => new()
    {
        Id = Guid.NewGuid(),
        WorkflowType = "Flow",
        State = "{}",
        Status = status,
        CreatedAt = updatedAt,
        UpdatedAt = updatedAt,
        NewWaitIds = waitId == null ? [] : [waitId.Value]
    };

    [Test]
    public async Task InMemoryStore_DeleteFinishedOlderThan_KeepsWaitingAndRecentInstances()
    {
        var now = DateTimeOffset.UtcNow;
        var store = _provider.GetRequiredService<ICatSagaStore>();
        var waitId = Guid.NewGuid();
        var oldCompleted = Saga(CatSagaStatus.Completed, now.AddDays(-40), waitId);
        var oldFailed = Saga(CatSagaStatus.Failed, now.AddDays(-40));
        var oldWaiting = Saga(CatSagaStatus.Waiting, now.AddDays(-40));
        var recent = Saga(CatSagaStatus.Completed, now.AddDays(-1));
        foreach (var saga in new[] { oldCompleted, oldFailed, oldWaiting, recent })
        {
            await store.AddAsync(saga);
        }

        var deleted = await _provider.GetRequiredService<ICatSagaMaintenanceStore>().DeleteFinishedOlderThanAsync(now.AddDays(-30));

        Assert.That(deleted, Is.EqualTo(2));
        Assert.That(await store.FindAsync(oldCompleted.Id), Is.Null);
        Assert.That(await store.FindByWaitAsync(waitId), Is.Null);
        Assert.That(await store.FindAsync(oldWaiting.Id), Is.Not.Null);
        Assert.That(await store.FindAsync(recent.Id), Is.Not.Null);
    }

    [Test]
    public async Task InMemoryStore_GetWaiting_PagesTheOldWaitingInstances_OldestFirst()
    {
        var now = DateTimeOffset.UtcNow;
        var store = _provider.GetRequiredService<ICatSagaStore>();
        var oldest = Saga(CatSagaStatus.Waiting, now.AddHours(-30));
        var older = Saga(CatSagaStatus.Waiting, now.AddHours(-20));
        var fresh = Saga(CatSagaStatus.Waiting, now.AddMinutes(-1));
        var failed = Saga(CatSagaStatus.Failed, now.AddHours(-40));
        foreach (var saga in new[] { older, fresh, oldest, failed })
        {
            await store.AddAsync(saga);
        }

        var maintenance = _provider.GetRequiredService<ICatSagaMaintenanceStore>();
        var page1 = await maintenance.GetWaitingAsync(now.AddHours(-1), 1);
        var page2 = await maintenance.GetWaitingAsync(now.AddHours(-1), 5, skip: 1);

        Assert.That(page1.Select(item => item.Id), Is.EqualTo(new[] { oldest.Id }));
        Assert.That(page2.Select(item => item.Id), Is.EqualTo(new[] { older.Id }));
    }

    [Test]
    public void AddCatSagasInMemoryStore_RegistersOneStoreForBothInterfaces()
    {
        Assert.That(_provider.GetRequiredService<ICatSagaMaintenanceStore>(), Is.SameAs(_provider.GetRequiredService<ICatSagaStore>()));
    }

    [Test]
    public async Task TheMeter_CountsTheInstancesAndTheAnswers()
    {
        var counts = new List<(string Name, string Tags)>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == CatSagasTelemetry.SourceName)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((instrument, _, tags, _) =>
            counts.Add((instrument.Name, string.Join(",", tags.ToArray().Select(tag => $"{tag.Key}={tag.Value}")))));
        listener.Start();

        CatSagaResult started;
        using (var scope = _provider.CreateScope())
        {
            started = await scope.ServiceProvider.GetRequiredService<ICatSagaRunner>().StartAsync<PaymentFlow, OrderState>(new OrderState());
        }

        var answer = new PaymentTaken { CorrelationId = started.InstanceId };
        foreach (var _ in Enumerable.Range(0, 2))
        {
            using var scope = _provider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<ICatServiceRequestHandler<PaymentTaken>>().HandleAsync(answer);
        }

        var saga = typeof(PaymentFlow).FullName;
        Assert.That(counts, Does.Contain((CatSagasTelemetry.InstancesName, $"saga={saga},status=started")));
        Assert.That(counts, Does.Contain((CatSagasTelemetry.InstancesName, $"saga={saga},status=completed")));
        Assert.That(counts, Does.Contain((CatSagasTelemetry.AnswersName, "outcome=resumed")));
        Assert.That(counts, Does.Contain((CatSagasTelemetry.AnswersName, "outcome=late")));
    }

    [Test]
    public async Task AnUnknownId_CountsAsRefused()
    {
        var counts = new List<string>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Name == CatSagasTelemetry.AnswersName)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((_, _, tags, _) => counts.Add($"{tags[0].Value}"));
        listener.Start();

        using var scope = _provider.CreateScope();
        var response = await scope.ServiceProvider.GetRequiredService<ICatServiceRequestHandler<PaymentTaken>>()
            .HandleAsync(new PaymentTaken { CorrelationId = Guid.NewGuid() });

        Assert.That(response, CatIs.FailedWith(Cat.Responses.Abstractions.CatResponseType.NotFound, "CAT-SAG-1001"));
        Assert.That(counts, Does.Contain(CatSagasTelemetry.OutcomeRefused));
    }
}
