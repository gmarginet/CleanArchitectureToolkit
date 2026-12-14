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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.DAPPER](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Dapper\.Abstractions Assembly](index.md 'index') >> [Cat\.Dapper\.Abstractions Namespace](Cat.Dapper.Abstractions.md 'Cat\.Dapper\.Abstractions')

## CatDbSessionTransactionExtensions Class

Runs a [ICatDbSession](ICatDbSession.md 'Cat\.Dapper\.Abstractions\.ICatDbSession') on a transaction that someone else started\.

```csharp
public static class CatDbSessionTransactionExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatDbSessionTransactionExtensions

| Methods | |
| :--- | :--- |
| [UseTransaction\(this ICatDbSession, DbTransaction\)](CatDbSessionTransactionExtensions.UseTransaction.JAUZL1M6545AF582VDB7TMTG9.md 'Cat\.Dapper\.Abstractions\.CatDbSessionTransactionExtensions\.UseTransaction\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Data\.Common\.DbTransaction\)') | Runs the session on the given transaction until the returned object is disposed\. A write that the session did before this call is not part of the transaction\. |
