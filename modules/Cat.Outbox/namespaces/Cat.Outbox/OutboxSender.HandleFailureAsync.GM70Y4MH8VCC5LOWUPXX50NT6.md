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
  
##### >> [Cat\.Outbox Assembly](index.md 'index') >> [Cat\.Outbox Namespace](Cat.Outbox.md 'Cat\.Outbox') >> [OutboxSender Class](OutboxSender.md 'Cat\.Outbox\.OutboxSender')

## OutboxSender\.HandleFailureAsync\(ICatOutboxStore, CatOutboxItem, Exception, CatOutboxOptions, CancellationToken\) Method

```csharp
private System.Threading.Tasks.Task HandleFailureAsync(Cat.Outbox.Abstractions.ICatOutboxStore store, Cat.Outbox.Abstractions.CatOutboxItem item, System.Exception exception, Cat.Outbox.CatOutboxOptions options, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='Cat.Outbox.OutboxSender.HandleFailureAsync(Cat.Outbox.Abstractions.ICatOutboxStore,Cat.Outbox.Abstractions.CatOutboxItem,System.Exception,Cat.Outbox.CatOutboxOptions,System.Threading.CancellationToken).store'></a>

`store` [ICatOutboxStore](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore')

<a name='Cat.Outbox.OutboxSender.HandleFailureAsync(Cat.Outbox.Abstractions.ICatOutboxStore,Cat.Outbox.Abstractions.CatOutboxItem,System.Exception,Cat.Outbox.CatOutboxOptions,System.Threading.CancellationToken).item'></a>

`item` [CatOutboxItem](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxItem.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem')

<a name='Cat.Outbox.OutboxSender.HandleFailureAsync(Cat.Outbox.Abstractions.ICatOutboxStore,Cat.Outbox.Abstractions.CatOutboxItem,System.Exception,Cat.Outbox.CatOutboxOptions,System.Threading.CancellationToken).exception'></a>

`exception` [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')

<a name='Cat.Outbox.OutboxSender.HandleFailureAsync(Cat.Outbox.Abstractions.ICatOutboxStore,Cat.Outbox.Abstractions.CatOutboxItem,System.Exception,Cat.Outbox.CatOutboxOptions,System.Threading.CancellationToken).options'></a>

`options` [CatOutboxOptions](CatOutboxOptions.md 'Cat\.Outbox\.CatOutboxOptions')

<a name='Cat.Outbox.OutboxSender.HandleFailureAsync(Cat.Outbox.Abstractions.ICatOutboxStore,Cat.Outbox.Abstractions.CatOutboxItem,System.Exception,Cat.Outbox.CatOutboxOptions,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')