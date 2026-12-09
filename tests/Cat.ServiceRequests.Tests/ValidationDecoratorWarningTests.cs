using Cat.Expressions.Extensions;
using Cat.ServiceRequests.Abstractions;
using Cat.ServiceRequests.Decorators.Logging.Extensions;
using Cat.ServiceRequests.Decorators.Validation.Extensions;
using Cat.ServiceRequests.Extensions;
using Cat.ServiceRequests.Tests.Helpers;
using Cat.Validators.Abstractions;
using Cat.Validators.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.ServiceRequests.Tests;

public record PingRequest : ICatServiceRequest;

public class PingRequestHandler : ICatServiceRequestHandler<PingRequest>
{
    public Task<Cat.Responses.Abstractions.ICatResponse> HandleAsync(PingRequest serviceRequest, CancellationToken cancellationToken = default)
        => Task.FromResult<Cat.Responses.Abstractions.ICatResponse>(Cat.Responses.CatResponse.Ok());
}

/// <summary>
/// A request type that has a validator but no validation decorator gets one warning, the first time it is handled.
/// </summary>
[TestFixture]
public class ValidationDecoratorWarningTests
{
    private const string Warning =
        "CreateOrderRequest has a validator, but no validation decorator runs it. Add AddCatServiceRequestsModuleValidationDecorator, or validate the request by hand.";

    private static ServiceProvider Build(bool validationDecorator = false, bool loggingDecorator = false)
    {
        var services = new ServiceCollection();
        services.AddSingleton<RequestRecorder>();
        services.AddScoped<ScopedMarker>();
        services.AddSingleton<LogCollector>();
        services.AddSingleton(typeof(ILogger<>), typeof(CollectingLogger<>));
        services.AddCatCompiledMemberExpressionCache();
        services.AddCatValidatorsModule(typeof(CreateOrderRequestValidator));
        services.AddCatServiceRequestsModule(typeof(CreateOrderRequestHandler));

        var provider = services.BuildServiceProvider();
        if (loggingDecorator)
        {
            provider.AddCatServiceRequestsModuleLoggingDecorator();
        }

        if (validationDecorator)
        {
            provider.AddCatServiceRequestsModuleValidationDecorator();
        }

        return provider;
    }

    private static string[] Warnings(ServiceProvider provider) =>
        provider.GetRequiredService<LogCollector>().Entries
            .Where(entry => entry.Level == LogLevel.Warning)
            .Select(entry => entry.Message)
            .ToArray();

    [Test]
    public async Task AValidatorWithoutTheDecorator_LogsTheWarningOnce()
    {
        await using var provider = Build();
        var processor = provider.GetRequiredService<ICatServiceRequestProcessor>();

        await processor.ProcessAsync(new CreateOrderRequest("one"));
        await processor.ProcessAsync(new CreateOrderRequest("two"));

        Assert.That(Warnings(provider), Is.EqualTo(new[] { Warning }));
    }

    [Test]
    public async Task AValidatorWithoutTheDecorator_LogsTheWarningOnceAcrossScopes()
    {
        await using var provider = Build();

        for (var i = 0; i < 3; i++)
        {
            using var scope = provider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<ICatServiceRequestProcessor>().ProcessAsync(new CreateOrderRequest("book"));
        }

        Assert.That(Warnings(provider), Has.Length.EqualTo(1));
    }

    [Test]
    public async Task AValidatorWithTheDecorator_LogsNothing()
    {
        await using var provider = Build(validationDecorator: true);

        await provider.GetRequiredService<ICatServiceRequestProcessor>().ProcessAsync(new CreateOrderRequest("book"));

        Assert.That(Warnings(provider), Is.Empty);
    }

    [Test]
    public async Task AValidatorWithTheDecoratorInsideAnotherDecorator_LogsNothing()
    {
        await using var provider = Build(validationDecorator: true, loggingDecorator: true);

        await provider.GetRequiredService<ICatServiceRequestProcessor>().ProcessAsync(new CreateOrderRequest("book"));

        Assert.That(Warnings(provider), Is.Empty);
    }

    [Test]
    public async Task ARequestWithoutAValidator_LogsNothing()
    {
        await using var provider = Build();

        await provider.GetRequiredService<ICatServiceRequestProcessor>().ProcessAsync(new PingRequest());

        Assert.That(Warnings(provider), Is.Empty);
    }

    [Test]
    public async Task ARequestWithAResultAndAValidatorWithoutTheDecorator_LogsTheWarning()
    {
        await using var provider = Build();

        await provider.GetRequiredService<ICatServiceRequestProcessor>().ProcessAsync(new GetOrderRequest(1));

        Assert.That(Warnings(provider), Is.EqualTo(new[]
        {
            "GetOrderRequest has a validator, but no validation decorator runs it. Add AddCatServiceRequestsModuleValidationDecorator, or validate the request by hand."
        }));
    }

    [Test]
    public async Task ModuleWithoutAnyValidators_LogsNothing()
    {
        var services = new ServiceCollection();
        services.AddSingleton<RequestRecorder>();
        services.AddScoped<ScopedMarker>();
        services.AddSingleton<LogCollector>();
        services.AddSingleton(typeof(ILogger<>), typeof(CollectingLogger<>));
        services.AddCatServiceRequestsModule(typeof(CreateOrderRequestHandler));
        await using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<ICatServiceRequestProcessor>().ProcessAsync(new CreateOrderRequest("book"));

        Assert.That(Warnings(provider), Is.Empty);
    }

    /// <summary>
    /// The check finds the validator interface and the decorator by name, so a rename in the other modules must fail here.
    /// </summary>
    [Test]
    public void TheTypeNamesTheCheckLooksFor_StillExist()
    {
        Assert.That(typeof(ICatValidator<>).FullName, Is.EqualTo("Cat.Validators.Abstractions.ICatValidator`1"));

        var decoratorAssembly = typeof(Cat.ServiceRequests.Decorators.Validation.Extensions.ServiceCollectionExtensions).Assembly;
        Assert.That(decoratorAssembly.GetType("Cat.ServiceRequests.Decorators.Validation.ValidationDecorator"), Is.Not.Null);
    }
}
