using Azure.Core;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Cat.Messaging.AzureServiceBus;
using Cat.Messaging.AzureServiceBus.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

// IStartupValidator runs the checks of ValidateOnStart, as the host does at startup. .NET 11 marks it obsolete
// in favor of IAsyncStartupValidator, which .NET 10 does not have, and this project tests both.
#pragma warning disable SYSLIB0066

namespace Cat.Messaging.Tests;

[TestFixture]
public class ConnectionOptionsTests
{
    private const string Namespace = "example.servicebus.windows.net";

    [Test]
    public async Task CreateClient_WithoutAConnectionString_UsesTheNamespaceAndTheCredential()
    {
        var options = new CatServiceBusOptions { FullyQualifiedNamespace = Namespace, Credential = new FakeCredential() };

        await using var client = ServiceCollectionExtensions.CreateClient(options);

        Assert.That(client.FullyQualifiedNamespace, Is.EqualTo(Namespace));
    }

    [Test]
    public async Task CreateClient_WithAConnectionString_UsesIt()
    {
        var options = new CatServiceBusOptions
        {
            ConnectionString = "Endpoint=sb://from-string.servicebus.windows.net/;SharedAccessKeyName=key;SharedAccessKey=secret",
            FullyQualifiedNamespace = Namespace,
            Credential = new FakeCredential()
        };

        await using var client = ServiceCollectionExtensions.CreateClient(options);

        Assert.That(client.FullyQualifiedNamespace, Is.EqualTo("from-string.servicebus.windows.net"));
    }

    [Test]
    public void CreateAdministrationClient_WithoutAConnectionString_UsesTheNamespaceAndTheCredential()
    {
        var options = new CatServiceBusOptions { FullyQualifiedNamespace = Namespace, Credential = new FakeCredential() };

        Assert.That(ServiceCollectionExtensions.CreateAdministrationClient(options), Is.Not.Null);
    }

    [Test]
    public void CreateClient_WithoutAConnectionStringAndWithoutACredential_ThrowsAClearError()
    {
        var options = new CatServiceBusOptions { FullyQualifiedNamespace = Namespace };

        var exception = Assert.Throws<InvalidOperationException>(() => ServiceCollectionExtensions.CreateClient(options));

        Assert.That(exception!.Message, Does.Contain("Credential"));
    }

    [Test]
    public void Startup_WithoutAConnection_Fails()
    {
        using var provider = Build(_ => { });

        var exception = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());

        Assert.That(exception!.Message, Does.Contain("ConnectionString").And.Contain("Credential"));
    }

    [Test]
    public void Startup_WithANamespaceButWithoutACredential_Fails()
    {
        using var provider = Build(options => options.FullyQualifiedNamespace = Namespace);

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    [Test]
    public void Startup_WithAConnectionString_Passes()
    {
        using var provider = Build(options => options.ConnectionString = "Endpoint=sb://localhost;SharedAccessKeyName=key;SharedAccessKey=secret");

        Assert.DoesNotThrow(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    [Test]
    public void Startup_WithANamespaceAndACredential_Passes()
    {
        using var provider = Build(options =>
        {
            options.FullyQualifiedNamespace = Namespace;
            options.Credential = new FakeCredential();
        });

        Assert.DoesNotThrow(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    [Test]
    public async Task Startup_WithAnOwnClientRegisteredFirst_SkipsTheCheck()
    {
        await using var ownClient = new ServiceBusClient(Namespace, new FakeCredential());
        var services = new ServiceCollection();
        services.AddSingleton(ownClient);
        services.AddSingleton(new ServiceBusAdministrationClient(Namespace, new FakeCredential()));
        services.AddCatMessagingAzureServiceBus(_ => { });
        await using var provider = services.BuildServiceProvider();

        // Without the rule nothing may be registered for the startup check at all, which is fine.
        Assert.DoesNotThrow(() => provider.GetService<IStartupValidator>()?.Validate());
        Assert.That(provider.GetRequiredService<ServiceBusClient>(), Is.SameAs(ownClient));
    }

    private static ServiceProvider Build(Action<CatServiceBusOptions> configure)
    {
        var services = new ServiceCollection();
        services.AddCatMessagingAzureServiceBus(configure);
        return services.BuildServiceProvider();
    }

    private sealed class FakeCredential : TokenCredential
    {
        public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            new("token", DateTimeOffset.UtcNow.AddHours(1));

        public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            new(GetToken(requestContext, cancellationToken));
    }
}
