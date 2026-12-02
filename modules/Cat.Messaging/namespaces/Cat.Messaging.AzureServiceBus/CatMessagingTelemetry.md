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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.MESSAGING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Messaging\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.Messaging\.AzureServiceBus Namespace](Cat.Messaging.AzureServiceBus.md 'Cat\.Messaging\.AzureServiceBus')

## CatMessagingTelemetry Class

The names of the meter and the metrics of the messaging module, for an alert, a dashboard or a test that listens to the meter\.
The dead letter metric of [AddCatDeadLetterMetric\(this IServiceCollection, Action&lt;CatDeadLetterMetricsOptions&gt;\)](ServiceCollectionExtensions.AddCatDeadLetterMetric.IL2F3QW92J28Y4BSCR55LT7H.md 'Cat\.Messaging\.AzureServiceBus\.Extensions\.ServiceCollectionExtensions\.AddCatDeadLetterMetric\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection, System\.Action\<Cat\.Messaging\.AzureServiceBus\.CatDeadLetterMetricsOptions\>\)') publishes them\.

```csharp
public static class CatMessagingTelemetry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatMessagingTelemetry

| Fields | |
| :--- | :--- |
| [DeadLetterReadFailuresName](CatMessagingTelemetry.DeadLetterReadFailuresName.md 'Cat\.Messaging\.AzureServiceBus\.CatMessagingTelemetry\.DeadLetterReadFailuresName') | The name of the counter of the queues and subscriptions whose dead letter count could not be read, tagged with [EntityTag](CatMessagingTelemetry.EntityTag.md 'Cat\.Messaging\.AzureServiceBus\.CatMessagingTelemetry\.EntityTag')\. Alert on it, so a metric that stopped working does not look like a quiet queue\. |
| [DeadLettersName](CatMessagingTelemetry.DeadLettersName.md 'Cat\.Messaging\.AzureServiceBus\.CatMessagingTelemetry\.DeadLettersName') | The name of the gauge of the dead letter messages per queue or subscription, tagged with [EntityTag](CatMessagingTelemetry.EntityTag.md 'Cat\.Messaging\.AzureServiceBus\.CatMessagingTelemetry\.EntityTag')\. |
| [EntityTag](CatMessagingTelemetry.EntityTag.md 'Cat\.Messaging\.AzureServiceBus\.CatMessagingTelemetry\.EntityTag') | The tag with the queue or subscription, such as `queue:Orders.Contracts.Messages.ReserveStock` or `subscription:Orders.Contracts.Messages.OrderPlaced/inventory`\. |
| [MeterName](CatMessagingTelemetry.MeterName.md 'Cat\.Messaging\.AzureServiceBus\.CatMessagingTelemetry\.MeterName') | The name of the meter\. Add it to the metrics of your OpenTelemetry setup\. `AddCatTelemetry` of `Cat.Telemetry` does it for you\. |
