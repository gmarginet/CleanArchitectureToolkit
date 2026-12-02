<link href="../../../../resources/styles/style.css" rel="stylesheet"/>
<table>
    <tr>
        <td colspan='6' style='text-align: center; font-weight: bold; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>
             Clean Architecture Toolkit for .NET
        </td>
    </tr>
    <tr>
        <td colspan='5' style='padding: 0; vertical-align: middle; border: none;'>
            Clean Architecture Toolkit is a clean, modular architecture foundation for .NET applications.<br>
            It embraces SOLID principles and focuses on maintainability, testability, and scalability through clear boundaries and pluggable design.</td>
        <td style='padding: 0; border: none;' width='220'>
            <img src='../../../../resources/logo/CatLogo.svg' alt='' width='200' style='padding: 15px; float: right; background: #121314; border-radius: 10px'/>
        </td>
    </tr>
    <tr>
        <td colspan='6' markdown='1' style='padding-left: 0; padding-right: 0; padding-top: 15px; padding-bottom: 0; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.EVENTPROCESSOR](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.EventProcessor\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.EventProcessor\.AzureServiceBus Namespace](Cat.EventProcessor.AzureServiceBus.md 'Cat\.EventProcessor\.AzureServiceBus')

## ServiceBusListener Class

Hosted service that starts one Azure Service Bus processor per declared message type, and stops them together\.
A command message is read from its queue, an event from the subscription of this service on its topic\.
A message type that needs sessions gets a session processor\.
The receiver continues the trace of the sender from the `Diagnostic-Id` of the message\.

```csharp
internal sealed class ServiceBusListener : Microsoft.Extensions.Hosting.IHostedService, System.IAsyncDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ServiceBusListener

Implements [Microsoft\.Extensions\.Hosting\.IHostedService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.ihostedservice 'Microsoft\.Extensions\.Hosting\.IHostedService'), [System\.IAsyncDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.iasyncdisposable 'System\.IAsyncDisposable')

| Constructors | |
| :--- | :--- |
| [ServiceBusListener\(ServiceBusClient, ICatReceiveRegistry, ICatMessageNameResolver, ICatMessageReceiver, IOptions&lt;CatEventProcessorServiceBusOptions&gt;, ListenerStatus, ILogger&lt;ServiceBusListener&gt;, IServiceProviderIsService\)](ServiceBusListener..ctor.99NF9IHL2Z2EVW0QVMFO1F988.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.ServiceBusListener\(ServiceBusClient, Cat\.EventProcessor\.Abstractions\.ICatReceiveRegistry, Cat\.Messaging\.Abstractions\.ICatMessageNameResolver, Cat\.EventProcessor\.Abstractions\.ICatMessageReceiver, Microsoft\.Extensions\.Options\.IOptions\<Cat\.EventProcessor\.AzureServiceBus\.CatEventProcessorServiceBusOptions\>, Cat\.EventProcessor\.AzureServiceBus\.ListenerStatus, Microsoft\.Extensions\.Logging\.ILogger\<Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\>, Microsoft\.Extensions\.DependencyInjection\.IServiceProviderIsService\)') | Creates the listener\. |

| Fields | |
| :--- | :--- |
| [AbandonDescriptionProperty](ServiceBusListener.AbandonDescriptionProperty.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.AbandonDescriptionProperty') | The application property that an abandon adds with the description, such as the message of the exception\. |
| [AbandonGrace](ServiceBusListener.AbandonGrace.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.AbandonGrace') | How long the stop still waits for the abandons after the host ran out of shutdown time\. |
| [AbandonReasonProperty](ServiceBusListener.AbandonReasonProperty.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.AbandonReasonProperty') | The application property that an abandon adds with the reason, such as the type of the exception or the error codes\. The bus keeps it on the message, so it shows in the dead letter queue after the last delivery\. |
| [MaxPropertyLength](ServiceBusListener.MaxPropertyLength.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.MaxPropertyLength') | The longest text an abandon puts in a property, so a long exception message does not fill the header of the message\. |
| [\_client](ServiceBusListener._client.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_client') | |
| [\_disposables](ServiceBusListener._disposables.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_disposables') | |
| [\_handlerCancellation](ServiceBusListener._handlerCancellation.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_handlerCancellation') | |
| [\_logger](ServiceBusListener._logger.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_logger') | |
| [\_nameResolver](ServiceBusListener._nameResolver.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_nameResolver') | |
| [\_options](ServiceBusListener._options.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_options') | |
| [\_receiver](ServiceBusListener._receiver.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_receiver') | |
| [\_registry](ServiceBusListener._registry.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_registry') | |
| [\_serviceProviderIsService](ServiceBusListener._serviceProviderIsService.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_serviceProviderIsService') | |
| [\_status](ServiceBusListener._status.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_status') | |
| [\_stoppers](ServiceBusListener._stoppers.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.\_stoppers') | |

| Methods | |
| :--- | :--- |
| [AbandonProperties\(CatSettlementResult\)](ServiceBusListener.AbandonProperties.TWQMQV2CADC73BGVO76953H93.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.AbandonProperties\(Cat\.EventProcessor\.Abstractions\.CatSettlementResult\)') | Builds the properties that an abandon adds to the message, so the reason shows in the dead letter queue after the last delivery\. |
| [BuildProcessorOptions\(Type, Nullable&lt;int&gt;, Action&lt;Type,ServiceBusProcessorOptions&gt;\)](ServiceBusListener.BuildProcessorOptions.VL2ZJ07LLCYM6C587P1RPUW0C.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.BuildProcessorOptions\(System\.Type, System\.Nullable\<int\>, System\.Action\<System\.Type,ServiceBusProcessorOptions\>\)') | Builds the options of a processor\. The concurrency of the message type is set first, then the callback runs, and `AutoCompleteMessages` is set to false after it, because the listener settles every message itself\. |
| [BuildSessionProcessorOptions\(Type, Nullable&lt;int&gt;, Action&lt;Type,ServiceBusSessionProcessorOptions&gt;\)](ServiceBusListener.BuildSessionProcessorOptions.G2P0NU9EE78FRWD3D48DQNZW.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.BuildSessionProcessorOptions\(System\.Type, System\.Nullable\<int\>, System\.Action\<System\.Type,ServiceBusSessionProcessorOptions\>\)') | Builds the options of a session processor\. The number of sessions of the message type is set first, then the callback runs, and `AutoCompleteMessages` is set to false after it, because the listener settles every message itself\. |
| [CheckInbox\(\)](ServiceBusListener.CheckInbox().md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.CheckInbox\(\)') | |
| [DisposeAsync\(\)](ServiceBusListener.DisposeAsync().md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.DisposeAsync\(\)') | Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources asynchronously\. |
| [HandleAsync\(CatReceiveRegistration, ServiceBusReceivedMessage, Func&lt;ServiceBusReceivedMessage,CancellationToken,Task&gt;, Func&lt;ServiceBusReceivedMessage,IDictionary&lt;string,object&gt;,CancellationToken,Task&gt;, Func&lt;ServiceBusReceivedMessage,string,string,CancellationToken,Task&gt;\)](ServiceBusListener.HandleAsync.1S31FGMO2A6JQ3JY6KXIMUK42.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.HandleAsync\(Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration, ServiceBusReceivedMessage, System\.Func\<ServiceBusReceivedMessage,System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\>, System\.Func\<ServiceBusReceivedMessage,System\.Collections\.Generic\.IDictionary\<string,object\>,System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\>, System\.Func\<ServiceBusReceivedMessage,string,string,System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\>\)') | Handles one message and settles it\. The settle calls get no token, because the SDK cancels its own token when the stop starts, and a message that is done must still be completed\. |
| [HandleErrorAsync\(ProcessErrorEventArgs\)](ServiceBusListener.HandleErrorAsync.JKBFTPPZ4C9QJ5VMZ5W5Y6785.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.HandleErrorAsync\(ProcessErrorEventArgs\)') | |
| [Shorten\(string\)](ServiceBusListener.Shorten.HICQICD8JRX4RVBGX22QPFDL2.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.Shorten\(string\)') | |
| [StartAsync\(CancellationToken\)](ServiceBusListener.StartAsync.EMSST205AWUWVFWT2RNZ0W8X9.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.StartAsync\(System\.Threading\.CancellationToken\)') | |
| [StartListenerAsync\(DeclaredEntity, string, CancellationToken\)](ServiceBusListener.StartListenerAsync.IMT4EBUSLHLQZ7ATACBM7WZ19.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.StartListenerAsync\(Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity, string, System\.Threading\.CancellationToken\)') | |
| [StopAsync\(CancellationToken\)](ServiceBusListener.StopAsync.81VAPC41JHSL14Q243AKDSTG.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.StopAsync\(System\.Threading\.CancellationToken\)') | Stops taking new messages and lets the running messages finish\. The SDK cancels the token of a running handler as soon as the stop starts, so the handlers get a token of their own, which is cancelled only when the host runs out of shutdown time\. A handler that is cancelled then has its message abandoned, so another instance takes it at once\. |
| [StopProcessorsAsync\(\)](ServiceBusListener.StopProcessorsAsync().md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener\.StopProcessorsAsync\(\)') | |
