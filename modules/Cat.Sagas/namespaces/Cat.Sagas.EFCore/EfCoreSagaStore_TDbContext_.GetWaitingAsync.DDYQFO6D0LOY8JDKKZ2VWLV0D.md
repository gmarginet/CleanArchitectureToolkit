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

## EfCoreSagaStore\<TDbContext\>\.GetWaitingAsync\(DateTimeOffset, int, int, CancellationToken\) Method

Gets the instances that wait and were last saved before the given time, the oldest first\. Use it to find a stuck saga,
such as one whose request or answer got lost\. Instances with the same time come in the order of their id, so the pages do not overlap\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<Cat.Sagas.Abstractions.CatSagaWaitingItem>> GetWaitingAsync(System.DateTimeOffset olderThan, int maxCount, int skip=0, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.GetWaitingAsync(System.DateTimeOffset,int,int,System.Threading.CancellationToken).olderThan'></a>

`olderThan` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time limit\. An instance that waits since before this time comes back\. A time with any offset works\.

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.GetWaitingAsync(System.DateTimeOffset,int,int,System.Threading.CancellationToken).maxCount'></a>

`maxCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of instances to get\.

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.GetWaitingAsync(System.DateTimeOffset,int,int,System.Threading.CancellationToken).skip'></a>

`skip` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of instances to skip, for the next page\.

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.GetWaitingAsync(System.DateTimeOffset,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [GetWaitingAsync\(DateTimeOffset, int, int, CancellationToken\)](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaMaintenanceStore.GetWaitingAsync.CDRA4FSYP28T8TZZCZUMKFWMC.md 'Cat\.Sagas\.Abstractions\.ICatSagaMaintenanceStore\.GetWaitingAsync\(System\.DateTimeOffset,System\.Int32,System\.Int32,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[CatSagaWaitingItem](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaWaitingItem.md 'Cat\.Sagas\.Abstractions\.CatSagaWaitingItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The instances that wait, without their state\.