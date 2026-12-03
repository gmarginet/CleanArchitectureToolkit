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

## EfCoreJobClaimStore\<TDbContext\>\.DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\) Method

Deletes the runs with a due time before the given time, whatever their status, the oldest first, in batches\.
The last run of every job stays, because the scheduler reads it to find a missed run\.
It runs at once\. Call it from a job of your own, so the table does not grow forever\.

```csharp
public System.Threading.Tasks.Task<int> DeleteOlderThanAsync(System.DateTimeOffset dueBefore, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Scheduling.EFCore.EfCoreJobClaimStore_TDbContext_.DeleteOlderThanAsync(System.DateTimeOffset,System.Threading.CancellationToken).dueBefore'></a>

`dueBefore` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time limit\. A run whose due time is before it is deleted\. A time with any offset works\.

<a name='Cat.Scheduling.EFCore.EfCoreJobClaimStore_TDbContext_.DeleteOlderThanAsync(System.DateTimeOffset,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\)](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRunStore.DeleteOlderThanAsync.2FZNTCFEPJS8E5IDNZUXDTE9D.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore\.DeleteOlderThanAsync\(System\.DateTimeOffset,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted runs\.