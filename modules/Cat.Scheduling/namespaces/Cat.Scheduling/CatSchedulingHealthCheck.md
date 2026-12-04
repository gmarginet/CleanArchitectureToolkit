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
  
##### >> [Cat\.Scheduling Assembly](index.md 'index') >> [Cat\.Scheduling Namespace](Cat.Scheduling.md 'Cat\.Scheduling')

## CatSchedulingHealthCheck Class

Reports a job whose last claimed due time is more than two due times behind its schedule\. A late job gives the failure status
of the registration, `Degraded` by default\. A store that cannot be read is always `Degraded`,
see `AddCatSchedulingHealthCheck`\.

```csharp
internal sealed class CatSchedulingHealthCheck : Microsoft.Extensions.Diagnostics.HealthChecks.IHealthCheck
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSchedulingHealthCheck

Implements [Microsoft\.Extensions\.Diagnostics\.HealthChecks\.IHealthCheck](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.diagnostics.healthchecks.ihealthcheck 'Microsoft\.Extensions\.Diagnostics\.HealthChecks\.IHealthCheck')

| Constructors | |
| :--- | :--- |
| [CatSchedulingHealthCheck\(ICatJobRegistry, ICatJobClaimStore, TimeProvider\)](CatSchedulingHealthCheck..ctor.TS6RFAE84UZ4E8AB34EMKKLAA.md 'Cat\.Scheduling\.CatSchedulingHealthCheck\.CatSchedulingHealthCheck\(Cat\.Scheduling\.Abstractions\.ICatJobRegistry, Cat\.Scheduling\.Abstractions\.ICatJobClaimStore, System\.TimeProvider\)') | Creates the check\. |

| Fields | |
| :--- | :--- |
| [AllowedMissedDueTimes](CatSchedulingHealthCheck.AllowedMissedDueTimes.md 'Cat\.Scheduling\.CatSchedulingHealthCheck\.AllowedMissedDueTimes') | |
| [\_registry](CatSchedulingHealthCheck._registry.md 'Cat\.Scheduling\.CatSchedulingHealthCheck\.\_registry') | |
| [\_store](CatSchedulingHealthCheck._store.md 'Cat\.Scheduling\.CatSchedulingHealthCheck\.\_store') | |
| [\_timeProvider](CatSchedulingHealthCheck._timeProvider.md 'Cat\.Scheduling\.CatSchedulingHealthCheck\.\_timeProvider') | |

| Methods | |
| :--- | :--- |
| [CheckHealthAsync\(HealthCheckContext, CancellationToken\)](CatSchedulingHealthCheck.CheckHealthAsync.7T8JCR3PH59WCYFFUFDNJFTX2.md 'Cat\.Scheduling\.CatSchedulingHealthCheck\.CheckHealthAsync\(Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthCheckContext, System\.Threading\.CancellationToken\)') | |
| [CountDueTimes\(CronSchedule, DateTimeOffset, DateTimeOffset\)](CatSchedulingHealthCheck.CountDueTimes.1KLQD4MJD2OKX446ARNPCSW43.md 'Cat\.Scheduling\.CatSchedulingHealthCheck\.CountDueTimes\(Cat\.Scheduling\.CronSchedule, System\.DateTimeOffset, System\.DateTimeOffset\)') | |
