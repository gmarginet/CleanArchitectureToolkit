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
  
##### >> [Cat\.Scheduling\.EFCore Assembly](index.md 'index') >> [Cat\.Scheduling\.EFCore Namespace](Cat.Scheduling.EFCore.md 'Cat\.Scheduling\.EFCore') >> [EfCoreJobClaimStore&lt;TDbContext&gt; Class](EfCoreJobClaimStore_TDbContext_.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>')

## EfCoreJobClaimStore\<TDbContext\>\.RenewLeaseAsync\(CatJobClaim, DateTimeOffset, CancellationToken\) Method

Moves the lease of a running run forward\. The scheduler calls it every half of [DeadAfter](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/CatJobOptions.DeadAfter.md 'Cat\.Scheduling\.Abstractions\.CatJobOptions\.DeadAfter')
while the job works, so a long job does not count as dead\.

```csharp
public System.Threading.Tasks.Task<bool> RenewLeaseAsync(Cat.Scheduling.Abstractions.CatJobClaim claim, System.DateTimeOffset leaseUntil, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Scheduling.EFCore.EfCoreJobClaimStore_TDbContext_.RenewLeaseAsync(Cat.Scheduling.Abstractions.CatJobClaim,System.DateTimeOffset,System.Threading.CancellationToken).claim'></a>

`claim` [CatJobClaim](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/CatJobClaim.md 'Cat\.Scheduling\.Abstractions\.CatJobClaim')

The claim of the run\.

<a name='Cat.Scheduling.EFCore.EfCoreJobClaimStore_TDbContext_.RenewLeaseAsync(Cat.Scheduling.Abstractions.CatJobClaim,System.DateTimeOffset,System.Threading.CancellationToken).leaseUntil'></a>

`leaseUntil` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The new end of the lease\.

<a name='Cat.Scheduling.EFCore.EfCoreJobClaimStore_TDbContext_.RenewLeaseAsync(Cat.Scheduling.Abstractions.CatJobClaim,System.DateTimeOffset,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [RenewLeaseAsync\(CatJobClaim, DateTimeOffset, CancellationToken\)](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRunStore.RenewLeaseAsync.DCZ4W410LYN6SK5SGLBLVR9A1.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore\.RenewLeaseAsync\(Cat\.Scheduling\.Abstractions\.CatJobClaim,System\.DateTimeOffset,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
`true` when the run was still running and got the new lease, `false` when it no longer runs in the store,
            for example because another instance marked it as abandoned\.