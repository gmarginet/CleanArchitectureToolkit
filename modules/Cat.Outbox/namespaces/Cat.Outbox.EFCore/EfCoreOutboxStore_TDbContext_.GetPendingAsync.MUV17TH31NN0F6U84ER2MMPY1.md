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

## EfCoreOutboxStore\<TDbContext\>\.GetPendingAsync\(int, CatOutboxOrderScope, DateTimeOffset, CancellationToken\) Method

Gets the pending messages that may be sent now, oldest first\.
It leaves out a row whose next try is later than [now](EfCoreOutboxStore_TDbContext_.GetPendingAsync.MUV17TH31NN0F6U84ER2MMPY1.md#Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).now 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)\.now')\.
It also leaves out a row when an older pending row of the same key failed at least once, so the order of the key is kept\.
The key depends on [orderScope](EfCoreOutboxStore_TDbContext_.GetPendingAsync.MUV17TH31NN0F6U84ER2MMPY1.md#Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).orderScope 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)\.orderScope'): the entity and the session, the whole outbox, or no key at all\.
A row that cannot be turned into a message comes back with its [ReadError](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxItem.ReadError.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.ReadError') set, and the store does not throw\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<Cat.Outbox.Abstractions.CatOutboxItem>> GetPendingAsync(int maxCount, Cat.Outbox.Abstractions.CatOutboxOrderScope orderScope, System.DateTimeOffset now, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).maxCount'></a>

`maxCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of messages to get\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).orderScope'></a>

`orderScope` [CatOutboxOrderScope](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxOrderScope.md 'Cat\.Outbox\.Abstractions\.CatOutboxOrderScope')

Which rows a failing row holds back\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [GetPendingAsync\(int, CatOutboxOrderScope, DateTimeOffset, CancellationToken\)](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.GetPendingAsync.1MV6720D25OLDI3X0FY0O68O3.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.GetPendingAsync\(System\.Int32,Cat\.Outbox\.Abstractions\.CatOutboxOrderScope,System\.DateTimeOffset,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[CatOutboxItem](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxItem.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The pending messages\.