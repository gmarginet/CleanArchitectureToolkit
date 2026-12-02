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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.OUTBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Outbox\.EFCore Assembly](index.md 'index') >> [Cat\.Outbox\.EFCore Namespace](Cat.Outbox.EFCore.md 'Cat\.Outbox\.EFCore') >> [EfCoreOutboxStore&lt;TDbContext&gt; Class](EfCoreOutboxStore_TDbContext_.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>')

## EfCoreOutboxStore\<TDbContext\>\.DeleteFailedOlderThanAsync\(DateTimeOffset, CancellationToken\) Method

Deletes the rows that failed before the given time\. Nothing else deletes a failed row\.
It runs at once and does not wait for a `SaveChanges`\.
Call it from your own job, after the time you give your support team to look at a failed message\.
A failed row holds the body and the properties of the message, so this is also how you stop keeping them\.

```csharp
public System.Threading.Tasks.Task<int> DeleteFailedOlderThanAsync(System.DateTimeOffset failedBefore, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.DeleteFailedOlderThanAsync(System.DateTimeOffset,System.Threading.CancellationToken).failedBefore'></a>

`failedBefore` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time limit\. A row that failed before this time is deleted\. A time with any offset works, the store turns it into UTC\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.DeleteFailedOlderThanAsync(System.DateTimeOffset,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [DeleteFailedOlderThanAsync\(DateTimeOffset, CancellationToken\)](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.DeleteFailedOlderThanAsync.OYUE5166QROWXUNNPFNHGY0U2.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.DeleteFailedOlderThanAsync\(System\.DateTimeOffset,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted rows\.