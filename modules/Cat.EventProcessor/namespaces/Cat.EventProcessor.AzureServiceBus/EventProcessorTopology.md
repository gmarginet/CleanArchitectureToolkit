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

## EventProcessorTopology Class

Default [ICatEventProcessorTopology](ICatEventProcessorTopology.md 'Cat\.EventProcessor\.AzureServiceBus\.ICatEventProcessorTopology'), on the administration client\.

```csharp
internal sealed class EventProcessorTopology : Cat.EventProcessor.AzureServiceBus.ICatEventProcessorTopology
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → EventProcessorTopology

Implements [ICatEventProcessorTopology](ICatEventProcessorTopology.md 'Cat\.EventProcessor\.AzureServiceBus\.ICatEventProcessorTopology')

| Constructors | |
| :--- | :--- |
| [EventProcessorTopology\(ServiceBusAdministrationClient, ICatReceiveRegistry, ICatMessageNameResolver, IOptions&lt;CatEventProcessorServiceBusOptions&gt;\)](EventProcessorTopology..ctor.FG9QW4TKX85KSNS1Q0INPQDX4.md 'Cat\.EventProcessor\.AzureServiceBus\.EventProcessorTopology\.EventProcessorTopology\(ServiceBusAdministrationClient, Cat\.EventProcessor\.Abstractions\.ICatReceiveRegistry, Cat\.Messaging\.Abstractions\.ICatMessageNameResolver, Microsoft\.Extensions\.Options\.IOptions\<Cat\.EventProcessor\.AzureServiceBus\.CatEventProcessorServiceBusOptions\>\)') | Creates the topology helper\. |

| Fields | |
| :--- | :--- |
| [\_admin](EventProcessorTopology._admin.md 'Cat\.EventProcessor\.AzureServiceBus\.EventProcessorTopology\.\_admin') | |
| [\_nameResolver](EventProcessorTopology._nameResolver.md 'Cat\.EventProcessor\.AzureServiceBus\.EventProcessorTopology\.\_nameResolver') | |
| [\_options](EventProcessorTopology._options.md 'Cat\.EventProcessor\.AzureServiceBus\.EventProcessorTopology\.\_options') | |
| [\_registry](EventProcessorTopology._registry.md 'Cat\.EventProcessor\.AzureServiceBus\.EventProcessorTopology\.\_registry') | |

| Methods | |
| :--- | :--- |
| [BuildSubscriptionOptions\(string, string, bool, Action&lt;CreateSubscriptionOptions&gt;\)](EventProcessorTopology.BuildSubscriptionOptions.WUR74DRE3GJJVO1I9VL76ZD2.md 'Cat\.EventProcessor\.AzureServiceBus\.EventProcessorTopology\.BuildSubscriptionOptions\(string, string, bool, System\.Action\<CreateSubscriptionOptions\>\)') | Builds the options of a subscription\. The module sets only the names and the session setting, so the defaults of Azure Service Bus apply until the callback changes them\. The session setting is applied after the callback, because the message type decides it\. |
| [EnsureSubscriptionsAsync\(CancellationToken\)](EventProcessorTopology.EnsureSubscriptionsAsync.WPZKOWE2CD1DA50DA4WAH79X5.md 'Cat\.EventProcessor\.AzureServiceBus\.EventProcessorTopology\.EnsureSubscriptionsAsync\(System\.Threading\.CancellationToken\)') | Creates the subscription of this service on the topic of every declared event, and skips what exists\. The topic must exist already\. All declared message types are checked before the first call to the bus\. A subscription that another deploy made in the meantime counts as skipped\. An event that needs sessions gets a subscription with sessions\. The `SubscriptionName` is needed only when an event is declared\. |
