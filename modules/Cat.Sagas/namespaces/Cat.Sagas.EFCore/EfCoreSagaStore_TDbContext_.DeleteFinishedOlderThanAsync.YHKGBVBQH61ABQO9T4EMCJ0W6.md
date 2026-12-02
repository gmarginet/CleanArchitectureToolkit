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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SAGAS](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Sagas\.EFCore Assembly](index.md 'index') >> [Cat\.Sagas\.EFCore Namespace](Cat.Sagas.EFCore.md 'Cat\.Sagas\.EFCore') >> [EfCoreSagaStore&lt;TDbContext&gt; Class](EfCoreSagaStore_TDbContext_.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>')

## EfCoreSagaStore\<TDbContext\>\.DeleteFinishedOlderThanAsync\(DateTimeOffset, CancellationToken\) Method

Deletes the completed and failed instances that were last saved before the given time, the oldest first, in batches\.
The wait ids of a deleted instance go with it\. An instance that waits is never deleted\.
It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\.

```csharp
public System.Threading.Tasks.Task<int> DeleteFinishedOlderThanAsync(System.DateTimeOffset finishedBefore, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.DeleteFinishedOlderThanAsync(System.DateTimeOffset,System.Threading.CancellationToken).finishedBefore'></a>

`finishedBefore` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time limit\. A time with any offset works, the store turns it into UTC\.

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.DeleteFinishedOlderThanAsync(System.DateTimeOffset,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [DeleteFinishedOlderThanAsync\(DateTimeOffset, CancellationToken\)](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaMaintenanceStore.DeleteFinishedOlderThanAsync.0HBZEN9D5AQTDDN2ODEJVOPZE.md 'Cat\.Sagas\.Abstractions\.ICatSagaMaintenanceStore\.DeleteFinishedOlderThanAsync\(System\.DateTimeOffset,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted instances\.