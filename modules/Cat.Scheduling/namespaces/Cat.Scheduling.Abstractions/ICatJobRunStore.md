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
  
##### >> [Cat\.Scheduling\.Abstractions Assembly](index.md 'index') >> [Cat\.Scheduling\.Abstractions Namespace](Cat.Scheduling.Abstractions.md 'Cat\.Scheduling\.Abstractions')

## ICatJobRunStore Interface

The calls of a claim store that keeps a lease on every run and a history of the runs: the renewal of the lease and the cleanup\.
It sits next to [ICatJobClaimStore](ICatJobClaimStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobClaimStore'), so a store of your own keeps working without it\.
The EF Core store of `Cat.Scheduling.EFCore` implements it\. The store in memory does not need it, because a run
and that store always stop together\.
A store that implements it also changes what [TryClaimAsync\(string, DateTimeOffset, DateTimeOffset, bool, TimeSpan, CancellationToken\)](ICatJobClaimStore.TryClaimAsync.3IGCHZF8DNHB1ZTJ9PSA7L5MD.md 'Cat\.Scheduling\.Abstractions\.ICatJobClaimStore\.TryClaimAsync\(string, System\.DateTimeOffset, System\.DateTimeOffset, bool, System\.TimeSpan, System\.Threading\.CancellationToken\)') does:
- A new run gets a lease until the time of the claim plus `deadAfter`.
- A run is busy while it is running and its lease has not run out, whatever its start.
- Every claim of a job first marks the running runs of that job whose lease ran out as failed, with the error code
              [AbandonedErrorCode](CatJobRunResult.AbandonedErrorCode.md 'Cat\.Scheduling\.Abstractions\.CatJobRunResult\.AbandonedErrorCode'). It does so also when the job allows overlap.

```csharp
public interface ICatJobRunStore
```

| Methods | |
| :--- | :--- |
| [DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\)](ICatJobRunStore.DeleteOlderThanAsync.2FZNTCFEPJS8E5IDNZUXDTE9D.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore\.DeleteOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the runs with a due time before the given time, whatever their status, the oldest first, in batches\. The last run of every job stays, because the scheduler reads it to find a missed run\. It runs at once\. Call it from a job of your own, so the table does not grow forever\. |
| [RenewLeaseAsync\(CatJobClaim, DateTimeOffset, CancellationToken\)](ICatJobRunStore.RenewLeaseAsync.DCZ4W410LYN6SK5SGLBLVR9A1.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore\.RenewLeaseAsync\(Cat\.Scheduling\.Abstractions\.CatJobClaim, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Moves the lease of a running run forward\. The scheduler calls it every half of [DeadAfter](CatJobOptions.DeadAfter.md 'Cat\.Scheduling\.Abstractions\.CatJobOptions\.DeadAfter') while the job works, so a long job does not count as dead\. |
