using Azure.Core;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace Cat.Messaging.AzureServiceBus;

/// <summary>
/// Settings of the Azure Service Bus transport.
/// Connect with <see cref="ConnectionString"/>, or with <see cref="FullyQualifiedNamespace"/> and <see cref="Credential"/>,
/// such as a managed identity. The connection string wins when both are set.
/// The module starts from the defaults of Azure Service Bus. Every <c>Configure</c> callback gets the SDK options
/// after the module has filled in its own values, so you can change anything.
/// </summary>
public class CatServiceBusOptions
{
    /// <summary>
    /// The connection string of the namespace, for the real service and for the emulator.
    /// Leave it empty to connect with <see cref="FullyQualifiedNamespace"/> and <see cref="Credential"/>.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// The host name of the namespace, such as <c>my-namespace.servicebus.windows.net</c>.
    /// Used with <see cref="Credential"/> when <see cref="ConnectionString"/> is empty.
    /// </summary>
    public string FullyQualifiedNamespace { get; set; } = string.Empty;

    /// <summary>
    /// The credential that signs in to the namespace, such as <c>DefaultAzureCredential</c> or <c>ManagedIdentityCredential</c>
    /// of the package <c>Azure.Identity</c>. The module does not reference that package, so you pass your own.
    /// Used with <see cref="FullyQualifiedNamespace"/> when <see cref="ConnectionString"/> is empty, for both the client and the administration client.
    /// </summary>
    public TokenCredential? Credential { get; set; }

    /// <summary>
    /// The connection string for the administration client, which creates the queues, topics and subscriptions.
    /// Leave it empty to use <see cref="ConnectionString"/>, or the credential when that is empty too. The emulator needs its own,
    /// because it answers management calls on a different port than the messages.
    /// </summary>
    public string AdministrationConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Changes the options of the <see cref="ServiceBusClient"/>, such as the retry options for failed calls to the bus.
    /// The module sets nothing here, so the defaults of the SDK apply.
    /// </summary>
    public Action<ServiceBusClientOptions>? ConfigureClient { get; set; }

    /// <summary>
    /// Changes the options of the <see cref="ServiceBusAdministrationClient"/>.
    /// The module sets nothing here, so the defaults of the SDK apply.
    /// </summary>
    public Action<ServiceBusAdministrationClientOptions>? ConfigureAdministrationClient { get; set; }

    /// <summary>
    /// Changes the options of a queue that the topology helper creates, such as the lock duration or the maximum delivery count.
    /// The module turns duplicate detection on before the callback runs, so the callback can turn it off.
    /// The module sets <see cref="CreateQueueOptions.RequiresSession"/> after the callback, because the message type decides it.
    /// </summary>
    public Action<CreateQueueOptions>? ConfigureQueue { get; set; }

    /// <summary>
    /// Changes the options of a topic that the topology helper creates.
    /// The module turns duplicate detection on before the callback runs, so the callback can turn it off.
    /// </summary>
    public Action<CreateTopicOptions>? ConfigureTopic { get; set; }

    internal string ResolveAdministrationConnectionString() =>
        string.IsNullOrWhiteSpace(AdministrationConnectionString) ? ConnectionString : AdministrationConnectionString;

    /// <summary>
    /// Tells whether the options can connect: a connection string, or a namespace with a credential.
    /// </summary>
    internal bool CanConnect() =>
        !string.IsNullOrWhiteSpace(ConnectionString) ||
        (!string.IsNullOrWhiteSpace(FullyQualifiedNamespace) && Credential is not null);
}
