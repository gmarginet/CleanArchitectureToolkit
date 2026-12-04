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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SCHEDULING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Scheduling Assembly](index.md 'index') >> [Cat\.Scheduling\.Extensions Namespace](Cat.Scheduling.Extensions.md 'Cat\.Scheduling\.Extensions') >> [ServiceCollectionExtensions Class](ServiceCollectionExtensions.md 'Cat\.Scheduling\.Extensions\.ServiceCollectionExtensions')

## ServiceCollectionExtensions\.AddCatSchedulingHealthCheck\(this IHealthChecksBuilder, string, HealthStatus, IEnumerable\<string\>\) Method

Adds a health check that reports a job that stopped running\. A job whose last claimed due time is more than two due times
behind its schedule gives [failureStatus](ServiceCollectionExtensions.AddCatSchedulingHealthCheck.GU8A7AGVTH2CDFZSN0GGRA4E6.md#Cat.Scheduling.Extensions.ServiceCollectionExtensions.AddCatSchedulingHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).failureStatus 'Cat\.Scheduling\.Extensions\.ServiceCollectionExtensions\.AddCatSchedulingHealthCheck\(this Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder, string, Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus, System\.Collections\.Generic\.IEnumerable\<string\>\)\.failureStatus')\. A store that cannot be read is always `Degraded`\.
It sees a job that stopped, not a job that fails: the error log and the counter
`cat.scheduling.runs` show a failure\. With the store in memory it knows nothing after a restart, until a job runs\.

```csharp
public static Microsoft.Extensions.DependencyInjection.IHealthChecksBuilder AddCatSchedulingHealthCheck(this Microsoft.Extensions.DependencyInjection.IHealthChecksBuilder builder, string name="cat-scheduling", Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus failureStatus=Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded, System.Collections.Generic.IEnumerable<string>? tags=null);
```
#### Parameters

<a name='Cat.Scheduling.Extensions.ServiceCollectionExtensions.AddCatSchedulingHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).builder'></a>

`builder` [Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.ihealthchecksbuilder 'Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder')

The health checks builder\.

<a name='Cat.Scheduling.Extensions.ServiceCollectionExtensions.AddCatSchedulingHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the check\. The default is `cat-scheduling`\.

<a name='Cat.Scheduling.Extensions.ServiceCollectionExtensions.AddCatSchedulingHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).failureStatus'></a>

`failureStatus` [Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.diagnostics.healthchecks.healthstatus 'Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus')

The status of a late job\. The default is `Degraded`\.

<a name='Cat.Scheduling.Extensions.ServiceCollectionExtensions.AddCatSchedulingHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).tags'></a>

`tags` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The tags of the check, to filter it on an endpoint\.

#### Returns
[Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.ihealthchecksbuilder 'Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder')  
The health checks builder\.

### Remarks
Be careful with `Unhealthy`\. The last due time comes from a store that every instance shares, so every instance
reports a late job at once, and a gateway that leaves out an unhealthy instance takes the whole service out\.
A restart may not fix a late job\. Use `Unhealthy` for an alert or a host that only runs workers, and not for liveness\.