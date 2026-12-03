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
  
##### >> [Cat\.Scheduling\.Resilience Assembly](index.md 'index') >> [Cat\.Scheduling\.Resilience Namespace](Cat.Scheduling.Resilience.md 'Cat\.Scheduling\.Resilience') >> [CatSchedulingResilienceOptions Class](CatSchedulingResilienceOptions.md 'Cat\.Scheduling\.Resilience\.CatSchedulingResilienceOptions')

## CatSchedulingResilienceOptions\.JobProfile Field

The name of the resilience profile for jobs\. `AddCatSchedulingResilience` adds it, unless your code defined a profile
with this name before\. A job is not a call to another service, so it gets long timeouts and a circuit breaker of its own:
- 2 retries, with an exponential delay that starts at 2 seconds.
- A timeout of 25 minutes per try and a total timeout of 50 minutes.
- The circuit breaker and the rate limiter with the defaults of [CatResilienceProfileOptions](../../../Cat.Resilience/namespaces/Cat.Resilience.Abstractions/CatResilienceProfileOptions.md 'Cat\.Resilience\.Abstractions\.CatResilienceProfileOptions'),
              in a pipeline of its own, so failing calls on another profile never block a job.

Configuration under `Cat:Resilience:Profiles:Job` changes it\.

```csharp
public const string JobProfile = "Job";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')