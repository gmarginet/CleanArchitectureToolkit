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
  
##### >> [Cat\.EventProcessor\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.EventProcessor\.AzureServiceBus\.Extensions Namespace](Cat.EventProcessor.AzureServiceBus.Extensions.md 'Cat\.EventProcessor\.AzureServiceBus\.Extensions') >> [ServiceCollectionExtensions Class](ServiceCollectionExtensions.md 'Cat\.EventProcessor\.AzureServiceBus\.Extensions\.ServiceCollectionExtensions')

## ServiceCollectionExtensions\.AddCatEventProcessorHealthCheck\(this IHealthChecksBuilder, string, HealthStatus, IEnumerable\<string\>\) Method

Adds the health check of the listeners\. It fails when a listener has stopped, or while a queue or subscription is missing
or cannot be read for lack of a right\. A failure gives [failureStatus](ServiceCollectionExtensions.AddCatEventProcessorHealthCheck.SPG2LSYOVNA1OF252EBIORCD2.md#Cat.EventProcessor.AzureServiceBus.Extensions.ServiceCollectionExtensions.AddCatEventProcessorHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).failureStatus 'Cat\.EventProcessor\.AzureServiceBus\.Extensions\.ServiceCollectionExtensions\.AddCatEventProcessorHealthCheck\(this Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder, string, Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus, System\.Collections\.Generic\.IEnumerable\<string\>\)\.failureStatus')\.
The check is always `Degraded` for a minute after another error\.
Ask for `Unhealthy` when a failure should take the instance out, such as on a host that only runs workers\.
Do not use the check for liveness, because a restart does not bring back a missing queue or subscription\.

```csharp
public static Microsoft.Extensions.DependencyInjection.IHealthChecksBuilder AddCatEventProcessorHealthCheck(this Microsoft.Extensions.DependencyInjection.IHealthChecksBuilder builder, string name="cat-event-processor", Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus failureStatus=Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded, System.Collections.Generic.IEnumerable<string>? tags=null);
```
#### Parameters

<a name='Cat.EventProcessor.AzureServiceBus.Extensions.ServiceCollectionExtensions.AddCatEventProcessorHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).builder'></a>

`builder` [Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.ihealthchecksbuilder 'Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder')

The health checks builder\.

<a name='Cat.EventProcessor.AzureServiceBus.Extensions.ServiceCollectionExtensions.AddCatEventProcessorHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the check\. The default is `cat-event-processor`\.

<a name='Cat.EventProcessor.AzureServiceBus.Extensions.ServiceCollectionExtensions.AddCatEventProcessorHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).failureStatus'></a>

`failureStatus` [Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.diagnostics.healthchecks.healthstatus 'Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus')

The status of a failure\. The default is `Degraded`, so the API keeps its traffic\.

<a name='Cat.EventProcessor.AzureServiceBus.Extensions.ServiceCollectionExtensions.AddCatEventProcessorHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).tags'></a>

`tags` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The tags of the check, to filter it on an endpoint\.

#### Returns
[Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.ihealthchecksbuilder 'Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder')  
The same builder, so calls can be chained\.