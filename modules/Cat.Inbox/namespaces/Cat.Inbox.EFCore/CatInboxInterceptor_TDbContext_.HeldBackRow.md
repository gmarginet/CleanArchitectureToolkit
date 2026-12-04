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

## CatInboxInterceptor\<TDbContext\>\.HeldBackRow Class

```csharp
private sealed record CatInboxInterceptor<TDbContext>.HeldBackRow : System.IEquatable<Cat.Inbox.EFCore.CatInboxInterceptor<TDbContext>.HeldBackRow>
    where TDbContext : Microsoft.EntityFrameworkCore.DbContext
```
#### Type parameters

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.HeldBackRow.TDbContext'></a>

`TDbContext`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → HeldBackRow

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cat\.Inbox\.EFCore\.CatInboxInterceptor\.HeldBackRow&lt;](CatInboxInterceptor_TDbContext_.HeldBackRow.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HeldBackRow')[TDbContext](CatInboxInterceptor_TDbContext_.HeldBackRow.md#Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.HeldBackRow.TDbContext 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HeldBackRow\.TDbContext')[&gt;](CatInboxInterceptor_TDbContext_.HeldBackRow.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HeldBackRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [HeldBackRow\(EntityEntry&lt;CatInboxMessage&gt;, DateTimeOffset\)](CatInboxInterceptor_TDbContext_.HeldBackRow..ctor.ZBA1C7Q7T7AWYDP0VH5R34734.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HeldBackRow\.HeldBackRow\(Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry\<Cat\.Inbox\.EFCore\.CatInboxMessage\>, System\.DateTimeOffset\)') | |

| Properties | |
| :--- | :--- |
| [Entry](CatInboxInterceptor_TDbContext_.HeldBackRow.Entry.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HeldBackRow\.Entry') | |
| [HandledAt](CatInboxInterceptor_TDbContext_.HeldBackRow.HandledAt.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HeldBackRow\.HandledAt') | |
