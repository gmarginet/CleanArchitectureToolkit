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

## CatEventProcessorServiceBusOptions Class

Settings of the Azure Service Bus listener\.
The listener starts from the defaults of Azure Service Bus\. Every `Configure` callback gets the SDK options
after the listener has filled in its own values, so you can change anything\.

```csharp
public class CatEventProcessorServiceBusOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatEventProcessorServiceBusOptions

| Properties | |
| :--- | :--- |
| [ConfigureProcessor](CatEventProcessorServiceBusOptions.ConfigureProcessor.md 'Cat\.EventProcessor\.AzureServiceBus\.CatEventProcessorServiceBusOptions\.ConfigureProcessor') | Changes the options of the processor of a message type that does not need sessions, such as the prefetch count\. The first argument is the message type\. The listener sets the concurrency of the message type before the callback runs, so the callback wins\. The listener sets [Azure\.Messaging\.ServiceBus\.ServiceBusProcessorOptions\.AutoCompleteMessages](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.servicebusprocessoroptions.autocompletemessages 'Azure\.Messaging\.ServiceBus\.ServiceBusProcessorOptions\.AutoCompleteMessages') to false after the callback, because it settles every message itself\. |
| [ConfigureSessionProcessor](CatEventProcessorServiceBusOptions.ConfigureSessionProcessor.md 'Cat\.EventProcessor\.AzureServiceBus\.CatEventProcessorServiceBusOptions\.ConfigureSessionProcessor') | Changes the options of the processor of a message type that needs sessions\. The first argument is the message type\. The listener sets the number of sessions of the message type before the callback runs, so the callback wins\. The listener sets [Azure\.Messaging\.ServiceBus\.ServiceBusSessionProcessorOptions\.AutoCompleteMessages](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.servicebussessionprocessoroptions.autocompletemessages 'Azure\.Messaging\.ServiceBus\.ServiceBusSessionProcessorOptions\.AutoCompleteMessages') to false after the callback, because it settles every message itself\. |
| [ConfigureSubscription](CatEventProcessorServiceBusOptions.ConfigureSubscription.md 'Cat\.EventProcessor\.AzureServiceBus\.CatEventProcessorServiceBusOptions\.ConfigureSubscription') | Changes the options of a subscription that the topology helper creates, such as the lock duration or the maximum delivery count\. The subscription options hold the names of the topic and the subscription\. The module sets [Azure\.Messaging\.ServiceBus\.Administration\.CreateSubscriptionOptions\.RequiresSession](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.administration.createsubscriptionoptions.requiressession 'Azure\.Messaging\.ServiceBus\.Administration\.CreateSubscriptionOptions\.RequiresSession') after the callback, because the message type decides it\. |
| [SubscriptionName](CatEventProcessorServiceBusOptions.SubscriptionName.md 'Cat\.EventProcessor\.AzureServiceBus\.CatEventProcessorServiceBusOptions\.SubscriptionName') | The name of the subscription this service uses on the topic of every event, usually the name of the service\. Command messages come from a queue, so they need no subscription\. |
