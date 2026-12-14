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

## ICatDbTransactionReceiver Interface

A session that can run on a transaction that someone else started, such as the one of Entity Framework Core\.
The session of `Cat.Dapper` implements it\. Implement it on a session of your own to use it with the same helpers\.

```csharp
public interface ICatDbTransactionReceiver
```

| Methods | |
| :--- | :--- |
| [ReleaseTransaction\(\)](ICatDbTransactionReceiver.ReleaseTransaction().md 'Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.ReleaseTransaction\(\)') | Lets go of the transaction of [UseTransaction\(DbTransaction\)](ICatDbTransactionReceiver.UseTransaction.X55UR3QIGFNOL3N1ZZ03HW0G.md 'Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.UseTransaction\(System\.Data\.Common\.DbTransaction\)'), so the session uses its own connection again\. Does nothing when the session holds no such transaction\. |
| [UseTransaction\(DbTransaction\)](ICatDbTransactionReceiver.UseTransaction.X55UR3QIGFNOL3N1ZZ03HW0G.md 'Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.UseTransaction\(System\.Data\.Common\.DbTransaction\)') | Runs the session on the given transaction and its connection, until [ReleaseTransaction\(\)](ICatDbTransactionReceiver.ReleaseTransaction().md 'Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.ReleaseTransaction\(\)')\. The session never commits, rolls back or disposes them, because they belong to the caller\. |
