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

## CatInboxInterceptor\<TDbContext\>\.HoldBack\(DbContext, EntityEntry\<CatInboxMessage\>\) Method

```csharp
private void HoldBack(Microsoft.EntityFrameworkCore.DbContext context, Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<Cat.Inbox.EFCore.CatInboxMessage>? tracked);
```
#### Parameters

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.HoldBack(Microsoft.EntityFrameworkCore.DbContext,Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry_Cat.Inbox.EFCore.CatInboxMessage_).context'></a>

`context` [Microsoft\.EntityFrameworkCore\.DbContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext 'Microsoft\.EntityFrameworkCore\.DbContext')

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.HoldBack(Microsoft.EntityFrameworkCore.DbContext,Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry_Cat.Inbox.EFCore.CatInboxMessage_).tracked'></a>

`tracked` [Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry&lt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.changetracking.entityentry-1 'Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry\`1')[CatInboxMessage](CatInboxMessage.md 'Cat\.Inbox\.EFCore\.CatInboxMessage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.changetracking.entityentry-1 'Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry\`1')