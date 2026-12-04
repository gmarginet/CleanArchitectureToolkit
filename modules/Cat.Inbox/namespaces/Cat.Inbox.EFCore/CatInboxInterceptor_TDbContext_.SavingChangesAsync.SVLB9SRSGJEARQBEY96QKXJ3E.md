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
  
##### >> [Cat\.Inbox\.EFCore Assembly](index.md 'index') >> [Cat\.Inbox\.EFCore Namespace](Cat.Inbox.EFCore.md 'Cat\.Inbox\.EFCore') >> [CatInboxInterceptor&lt;TDbContext&gt; Class](CatInboxInterceptor_TDbContext_.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>')

## CatInboxInterceptor\<TDbContext\>\.SavingChangesAsync\(DbContextEventData, InterceptionResult\<int\>, CancellationToken\) Method

```csharp
public System.Threading.Tasks.ValueTask<Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult<int>> SavingChangesAsync(Microsoft.EntityFrameworkCore.Diagnostics.DbContextEventData eventData, Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult<int> result, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.SavingChangesAsync(Microsoft.EntityFrameworkCore.Diagnostics.DbContextEventData,Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult_int_,System.Threading.CancellationToken).eventData'></a>

`eventData` [Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextEventData](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.dbcontexteventdata 'Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextEventData')

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.SavingChangesAsync(Microsoft.EntityFrameworkCore.Diagnostics.DbContextEventData,Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult_int_,System.Threading.CancellationToken).result'></a>

`result` [Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.interceptionresult-1 'Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.interceptionresult-1 'Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult\`1')

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.SavingChangesAsync(Microsoft.EntityFrameworkCore.Diagnostics.DbContextEventData,Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Implements [SavingChangesAsync\(DbContextEventData, InterceptionResult&lt;int&gt;, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.isavechangesinterceptor.savingchangesasync#microsoft-entityframeworkcore-diagnostics-isavechangesinterceptor-savingchangesasync(microsoft-entityframeworkcore-diagnostics-dbcontexteventdata-microsoft-entityframeworkcore-diagnostics-interceptionresult{system-int32}-system-threading-cancellationtoken) 'Microsoft\.EntityFrameworkCore\.Diagnostics\.ISaveChangesInterceptor\.SavingChangesAsync\(Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextEventData,Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult\{System\.Int32\},System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.ValueTask&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1 'System\.Threading\.Tasks\.ValueTask\`1')[Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult&lt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.interceptionresult-1 'Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.interceptionresult-1 'Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1 'System\.Threading\.Tasks\.ValueTask\`1')