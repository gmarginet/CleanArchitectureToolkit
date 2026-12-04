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
  
##### >> [Cat\.Inbox\.EFCore Assembly](index.md 'index') >> [Cat\.Inbox\.EFCore\.Extensions Namespace](Cat.Inbox.EFCore.Extensions.md 'Cat\.Inbox\.EFCore\.Extensions')

## DbContextOptionsBuilderExtensions Class

Adds the interceptor of the inbox to a context that `AddCatInboxEfCore` can't reach\.

```csharp
public static class DbContextOptionsBuilderExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DbContextOptionsBuilderExtensions

| Methods | |
| :--- | :--- |
| [AddCatInboxInterceptor&lt;TDbContext&gt;\(this DbContextOptionsBuilder, ILoggerFactory\)](DbContextOptionsBuilderExtensions.AddCatInboxInterceptor.PP2VYVGI3GGGFDSDXR2911PB7.md 'Cat\.Inbox\.EFCore\.Extensions\.DbContextOptionsBuilderExtensions\.AddCatInboxInterceptor\<TDbContext\>\(this Microsoft\.EntityFrameworkCore\.DbContextOptionsBuilder, Microsoft\.Extensions\.Logging\.ILoggerFactory\)') | Adds the interceptor that puts the mark of the inbox in the first save of the work\. Call it in `OnConfiguring` of a context that only configures itself there\. `AddCatInboxEfCore` adds it to every other context, and the line next to it does no harm\. |
