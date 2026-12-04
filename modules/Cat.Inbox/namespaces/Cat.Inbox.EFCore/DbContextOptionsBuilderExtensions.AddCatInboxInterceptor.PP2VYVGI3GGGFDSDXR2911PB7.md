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
  
##### >> [Cat\.Inbox\.EFCore Assembly](index.md 'index') >> [Cat\.Inbox\.EFCore\.Extensions Namespace](Cat.Inbox.EFCore.Extensions.md 'Cat\.Inbox\.EFCore\.Extensions') >> [DbContextOptionsBuilderExtensions Class](DbContextOptionsBuilderExtensions.md 'Cat\.Inbox\.EFCore\.Extensions\.DbContextOptionsBuilderExtensions')

## DbContextOptionsBuilderExtensions\.AddCatInboxInterceptor\<TDbContext\>\(this DbContextOptionsBuilder, ILoggerFactory\) Method

Adds the interceptor that puts the mark of the inbox in the first save of the work\. Call it in `OnConfiguring` of a context that only
configures itself there\. `AddCatInboxEfCore` adds it to every other context, and the line next to it does no harm\.

```csharp
public static Microsoft.EntityFrameworkCore.DbContextOptionsBuilder AddCatInboxInterceptor<TDbContext>(this Microsoft.EntityFrameworkCore.DbContextOptionsBuilder optionsBuilder, Microsoft.Extensions.Logging.ILoggerFactory? loggerFactory=null)
    where TDbContext : Microsoft.EntityFrameworkCore.DbContext;
```
#### Type parameters

<a name='Cat.Inbox.EFCore.Extensions.DbContextOptionsBuilderExtensions.AddCatInboxInterceptor_TDbContext_(thisMicrosoft.EntityFrameworkCore.DbContextOptionsBuilder,Microsoft.Extensions.Logging.ILoggerFactory).TDbContext'></a>

`TDbContext`

The context type of the inbox store, the same one as in `AddCatInboxEfCore`\.
#### Parameters

<a name='Cat.Inbox.EFCore.Extensions.DbContextOptionsBuilderExtensions.AddCatInboxInterceptor_TDbContext_(thisMicrosoft.EntityFrameworkCore.DbContextOptionsBuilder,Microsoft.Extensions.Logging.ILoggerFactory).optionsBuilder'></a>

`optionsBuilder` [Microsoft\.EntityFrameworkCore\.DbContextOptionsBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontextoptionsbuilder 'Microsoft\.EntityFrameworkCore\.DbContextOptionsBuilder')

The options builder of the context\.

<a name='Cat.Inbox.EFCore.Extensions.DbContextOptionsBuilderExtensions.AddCatInboxInterceptor_TDbContext_(thisMicrosoft.EntityFrameworkCore.DbContextOptionsBuilder,Microsoft.Extensions.Logging.ILoggerFactory).loggerFactory'></a>

`loggerFactory` [Microsoft\.Extensions\.Logging\.ILoggerFactory](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.iloggerfactory 'Microsoft\.Extensions\.Logging\.ILoggerFactory')

Logs the warning of a second save after the mark\. Optional\.

#### Returns
[Microsoft\.EntityFrameworkCore\.DbContextOptionsBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontextoptionsbuilder 'Microsoft\.EntityFrameworkCore\.DbContextOptionsBuilder')  
The same options builder, so calls can be chained\.