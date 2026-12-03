using Cat.Demo.InventoryService.Contracts.ServiceRequests;
using Cat.Demo.InventoryService.CoreService.Commands;
using Cat.Demo.InventoryService.CoreService.ServiceRequestHandlers;
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.UnitTesting.Commands;
using Cat.UnitTesting.Responses.NUnit;

namespace Cat.Demo.InventoryService.CoreService.Tests;

[TestFixture]
public class CleanUpJobRunsRequestHandlerTests
{
    private FakeCommandProcessor _commandProcessor = null!;

    [SetUp]
    public void SetUp()
    {
        _commandProcessor = new FakeCommandProcessor();
    }

    [Test]
    public async Task Handle_ShouldSendTheCommandWithTheRetentionLimit()
    {
        var now = new DateTimeOffset(2026, 11, 19, 2, 20, 0, TimeSpan.Zero);
        var handler = new CleanUpJobRunsRequestHandler(_commandProcessor, new FixedTimeProvider(now));

        var response = await handler.HandleAsync(new CleanUpJobRunsRequest());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, CatIs.SucceededWith(CatResponseType.NoContent));
            Assert.That(_commandProcessor.Commands.Single(), Is.EqualTo(new JobRunCleanUpCommand(now - CleanUpJobRunsRequestHandler.Retention)));
        }
    }

    [Test]
    public async Task Handle_WhenTheCommandFails_ShouldPassTheFailureOn()
    {
        _commandProcessor.DefaultResponse = CatResponse.InternalServerError();
        var handler = new CleanUpJobRunsRequestHandler(_commandProcessor, TimeProvider.System);

        var response = await handler.HandleAsync(new CleanUpJobRunsRequest());

        Assert.That(response, CatIs.Failed);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
