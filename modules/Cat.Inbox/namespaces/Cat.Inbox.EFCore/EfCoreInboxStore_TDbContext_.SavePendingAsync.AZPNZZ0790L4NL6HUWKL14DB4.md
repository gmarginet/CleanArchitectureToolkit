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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.INBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Inbox\.EFCore Assembly](index.md 'index') >> [Cat\.Inbox\.EFCore Namespace](Cat.Inbox.EFCore.md 'Cat\.Inbox\.EFCore') >> [EfCoreInboxStore&lt;TDbContext&gt; Class](EfCoreInboxStore_TDbContext_.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>')

## EfCoreInboxStore\<TDbContext\>\.SavePendingAsync\(CancellationToken\) Method

Saves a row of [Add\(string, string\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.Add.U5V1EPHTLIOR0PP9HU7E6POH5.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.Add\(System\.String,System\.String\)') or a mark of [MarkHandled\(string\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(System\.String\)') that is still not saved, such as after a handler that saves nothing\.
A mark that went out with the work is not saved again\. The receiver and the endpoint filter call it only after a success\.
A store on a unit of work also saves the other changes that are still pending in it, such as an outbox row\.

```csharp
public System.Threading.Tasks.Task<bool> SavePendingAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.SavePendingAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [SavePendingAsync\(CancellationToken\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.SavePendingAsync.SKK2NPURA5X25SMBANI16PRK5.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.SavePendingAsync\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an inbox row was saved, false when none was pending\.