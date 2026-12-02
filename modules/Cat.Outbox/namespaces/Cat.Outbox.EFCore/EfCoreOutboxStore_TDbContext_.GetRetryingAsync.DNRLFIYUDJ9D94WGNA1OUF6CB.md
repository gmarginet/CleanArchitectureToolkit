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

## EfCoreOutboxStore\<TDbContext\>\.GetRetryingAsync\(int, int, CancellationToken\) Method

Gets the pending messages that failed at least once and that the sender still tries, the oldest first\.
A blocked key shows up here, also when `MaxAttempts` is null and the row never fails for good\.
Rows with the same stored time come in the order of their ID, so the pages do not overlap\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<Cat.Outbox.Abstractions.CatOutboxRetryingItem>> GetRetryingAsync(int maxCount, int skip=0, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetRetryingAsync(int,int,System.Threading.CancellationToken).maxCount'></a>

`maxCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of messages to get\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetRetryingAsync(int,int,System.Threading.CancellationToken).skip'></a>

`skip` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of messages to skip, for the next page\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetRetryingAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [GetRetryingAsync\(int, int, CancellationToken\)](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.GetRetryingAsync.3EHRAFRG1Q9LZCDJ7W0QKLEYA.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.GetRetryingAsync\(System\.Int32,System\.Int32,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[CatOutboxRetryingItem](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxRetryingItem.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The messages that still try\.