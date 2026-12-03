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
  
##### >> [Cat\.Scheduling\.EFCore Assembly](index.md 'index') >> [Cat\.Scheduling\.EFCore Namespace](Cat.Scheduling.EFCore.md 'Cat\.Scheduling\.EFCore')

## EfCoreJobClaimStore\<TDbContext\> Class

[ICatJobClaimStore](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobClaimStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobClaimStore') and [ICatJobRunStore](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRunStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore') on a `DbContext` of the service\.
            The unique key on the job name and the due time decides which instance gets the claim:
            the instance whose insert succeeds runs the job\. Every run holds a lease in [LeaseUntil](CatJobRun.LeaseUntil.md 'Cat\.Scheduling\.EFCore\.CatJobRun\.LeaseUntil'),
            which the running instance renews, so a run whose instance died frees the job once its lease runs out\.

```csharp
internal sealed class EfCoreJobClaimStore<TDbContext> : Cat.Scheduling.Abstractions.ICatJobClaimStore, Cat.Scheduling.Abstractions.ICatJobRunStore
    where TDbContext : Microsoft.EntityFrameworkCore.DbContext
```
#### Type parameters

<a name='Cat.Scheduling.EFCore.EfCoreJobClaimStore_TDbContext_.TDbContext'></a>

`TDbContext`

The context that holds the job run table, see [AddCatScheduling\(this ModelBuilder\)](ModelBuilderExtensions.AddCatScheduling.AIU68307FR4A2EMPKCIBK347A.md 'Cat\.Scheduling\.EFCore\.ModelBuilderExtensions\.AddCatScheduling\(this Microsoft\.EntityFrameworkCore\.ModelBuilder\)')\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → EfCoreJobClaimStore\<TDbContext\>

Implements [ICatJobClaimStore](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobClaimStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobClaimStore'), [ICatJobRunStore](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRunStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore')

| Constructors | |
| :--- | :--- |
| [EfCoreJobClaimStore\(IServiceScopeFactory\)](EfCoreJobClaimStore_TDbContext_..ctor.2BK1CYY5G1EJ009QRYNQQB4AE.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.EfCoreJobClaimStore\(Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory\)') | Creates the store\. |

| Fields | |
| :--- | :--- |
| [DeleteChunkSize](EfCoreJobClaimStore_TDbContext_.DeleteChunkSize.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.DeleteChunkSize') | The number of rows one delete of the cleanup removes at most\. |
| [MaxErrorCodeLength](EfCoreJobClaimStore_TDbContext_.MaxErrorCodeLength.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.MaxErrorCodeLength') | The longest error code\. The column `ErrorCode` holds 200 characters, so a longer code is cut\. |
| [\_scopeFactory](EfCoreJobClaimStore_TDbContext_._scopeFactory.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.\_scopeFactory') | |

| Methods | |
| :--- | :--- |
| [CompleteAsync\(CatJobClaim, CatJobRunResult, DateTimeOffset, CancellationToken\)](EfCoreJobClaimStore_TDbContext_.CompleteAsync.Q6Z7B87Q52KVVTYKSTRA682D7.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.CompleteAsync\(Cat\.Scheduling\.Abstractions\.CatJobClaim, Cat\.Scheduling\.Abstractions\.CatJobRunResult, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Records how a claimed run ended\. |
| [DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\)](EfCoreJobClaimStore_TDbContext_.DeleteOlderThanAsync.L51OKSWOXYN6POBOGY86U1N3A.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.DeleteOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the runs with a due time before the given time, whatever their status, the oldest first, in batches\. The last run of every job stays, because the scheduler reads it to find a missed run\. It runs at once\. Call it from a job of your own, so the table does not grow forever\. |
| [ExistsAsync\(string, DateTime, CancellationToken\)](EfCoreJobClaimStore_TDbContext_.ExistsAsync.OS9YAY5KMENO1FADOU2IDHOI6.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.ExistsAsync\(string, System\.DateTime, System\.Threading\.CancellationToken\)') | |
| [GetLastDueTimeAsync\(string, CancellationToken\)](EfCoreJobClaimStore_TDbContext_.GetLastDueTimeAsync.LYOZ2P4TPWUTP1PK6CYO3HECC.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.GetLastDueTimeAsync\(string, System\.Threading\.CancellationToken\)') | Gets the latest due time that was claimed for a job\. The scheduler uses it at startup to find missed runs, and the health check of `AddCatSchedulingHealthCheck` to find a job that stopped running\. |
| [RenewLeaseAsync\(CatJobClaim, DateTimeOffset, CancellationToken\)](EfCoreJobClaimStore_TDbContext_.RenewLeaseAsync.Y51OYW42M3LA1BZ9A250YHXA5.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.RenewLeaseAsync\(Cat\.Scheduling\.Abstractions\.CatJobClaim, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Moves the lease of a running run forward\. The scheduler calls it every half of [DeadAfter](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/CatJobOptions.DeadAfter.md 'Cat\.Scheduling\.Abstractions\.CatJobOptions\.DeadAfter') while the job works, so a long job does not count as dead\. |
| [TryClaimAsync\(string, DateTimeOffset, DateTimeOffset, bool, TimeSpan, CancellationToken\)](EfCoreJobClaimStore_TDbContext_.TryClaimAsync.8XQHWC8KZP7YXN7BKF2WY4XO6.md 'Cat\.Scheduling\.EFCore\.EfCoreJobClaimStore\<TDbContext\>\.TryClaimAsync\(string, System\.DateTimeOffset, System\.DateTimeOffset, bool, System\.TimeSpan, System\.Threading\.CancellationToken\)') | Tries to claim the job for a due time\. Exactly one caller gets [Claimed](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/CatJobClaimStatus.md#Cat.Scheduling.Abstractions.CatJobClaimStatus.Claimed 'Cat\.Scheduling\.Abstractions\.CatJobClaimStatus\.Claimed') for the same job and due time\. |
