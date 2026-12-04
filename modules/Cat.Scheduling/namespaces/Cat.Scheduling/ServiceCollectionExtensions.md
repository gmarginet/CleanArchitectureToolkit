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
  
##### >> [Cat\.Scheduling Assembly](index.md 'index') >> [Cat\.Scheduling\.Extensions Namespace](Cat.Scheduling.Extensions.md 'Cat\.Scheduling\.Extensions')

## ServiceCollectionExtensions Class

Registration helpers for the scheduler\.

```csharp
public static class ServiceCollectionExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ServiceCollectionExtensions

| Fields | |
| :--- | :--- |
| [ConfigurationSectionName](ServiceCollectionExtensions.ConfigurationSectionName.md 'Cat\.Scheduling\.Extensions\.ServiceCollectionExtensions\.ConfigurationSectionName') | The configuration section that holds the settings per job, in the form `CatScheduling:Jobs:clean-up-order-counters:Cron`\. |

| Methods | |
| :--- | :--- |
| [AddCatScheduling\(this IServiceCollection, IConfiguration, Action&lt;CatSchedulerBuilder&gt;\)](ServiceCollectionExtensions.AddCatScheduling.MNVW197CZUUNU0H4L6NWFQM2B.md 'Cat\.Scheduling\.Extensions\.ServiceCollectionExtensions\.AddCatScheduling\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection, Microsoft\.Extensions\.Configuration\.IConfiguration, System\.Action\<Cat\.Scheduling\.CatSchedulerBuilder\>\)') | Registers the scheduler, the jobs the service declares and the runner\. The scheduler starts with the host\. The settings per job come from the code\. The configuration wins, so whoever runs the service can change a cron expression or switch a job off without a build\. A cron expression or a time zone that is not valid throws here, so the service fails at startup, and so does a [DeadAfter](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/CatJobOptions.DeadAfter.md 'Cat\.Scheduling\.Abstractions\.CatJobOptions\.DeadAfter') of zero or less\. A second call adds its jobs to the first, so a feature can declare its own job\. A job name that two calls declare throws, and so do two calls that set a different system user with [RunAs\(string\)](CatSchedulerBuilder.RunAs.UCXM2LF3HCK6CO1308R8YWL34.md 'Cat\.Scheduling\.CatSchedulerBuilder\.RunAs\(string\)'), because that is one setting for the service\. A call without [RunAs\(string\)](CatSchedulerBuilder.RunAs.UCXM2LF3HCK6CO1308R8YWL34.md 'Cat\.Scheduling\.CatSchedulerBuilder\.RunAs\(string\)') takes the name of the other call\. Register the service request module too\. The claim store is in memory unless you register another one, such as the EF Core store of `Cat.Scheduling.EFCore`\. |
| [AddCatSchedulingHealthCheck\(this IHealthChecksBuilder, string, HealthStatus, IEnumerable&lt;string&gt;\)](ServiceCollectionExtensions.AddCatSchedulingHealthCheck.GU8A7AGVTH2CDFZSN0GGRA4E6.md 'Cat\.Scheduling\.Extensions\.ServiceCollectionExtensions\.AddCatSchedulingHealthCheck\(this Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder, string, Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus, System\.Collections\.Generic\.IEnumerable\<string\>\)') | Adds a health check that reports a job that stopped running\. A job whose last claimed due time is more than two due times behind its schedule gives [failureStatus](ServiceCollectionExtensions.AddCatSchedulingHealthCheck.GU8A7AGVTH2CDFZSN0GGRA4E6.md#Cat.Scheduling.Extensions.ServiceCollectionExtensions.AddCatSchedulingHealthCheck(thisMicrosoft.Extensions.DependencyInjection.IHealthChecksBuilder,string,Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus,System.Collections.Generic.IEnumerable_string_).failureStatus 'Cat\.Scheduling\.Extensions\.ServiceCollectionExtensions\.AddCatSchedulingHealthCheck\(this Microsoft\.Extensions\.DependencyInjection\.IHealthChecksBuilder, string, Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthStatus, System\.Collections\.Generic\.IEnumerable\<string\>\)\.failureStatus')\. A store that cannot be read is always `Degraded`\. It sees a job that stopped, not a job that fails: the error log and the counter `cat.scheduling.runs` show a failure\. With the store in memory it knows nothing after a restart, until a job runs\. |
| [FindInstance&lt;T&gt;\(IServiceCollection\)](ServiceCollectionExtensions.FindInstance.VLSO9Q66604TEFYZZUY60KCLD.md 'Cat\.Scheduling\.Extensions\.ServiceCollectionExtensions\.FindInstance\<T\>\(Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)') | |
