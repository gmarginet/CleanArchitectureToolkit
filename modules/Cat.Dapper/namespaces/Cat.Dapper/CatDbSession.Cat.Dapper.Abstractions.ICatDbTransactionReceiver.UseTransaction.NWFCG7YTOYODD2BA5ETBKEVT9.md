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
  
##### >> [Cat\.Dapper Assembly](index.md 'index') >> [Cat\.Dapper Namespace](Cat.Dapper.md 'Cat\.Dapper') >> [CatDbSession Class](CatDbSession.md 'Cat\.Dapper\.CatDbSession')

## Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.UseTransaction\(DbTransaction\) Method

Runs the session on the given transaction and its connection, until [ReleaseTransaction\(\)](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbTransactionReceiver.ReleaseTransaction().md 'Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.ReleaseTransaction')\.
The session never commits, rolls back or disposes them, because they belong to the caller\.

```csharp
void Cat.Dapper.Abstractions.ICatDbTransactionReceiver.UseTransaction(System.Data.Common.DbTransaction transaction);
```
#### Parameters

<a name='Cat.Dapper.CatDbSession.Cat.Dapper.Abstractions.ICatDbTransactionReceiver.UseTransaction(System.Data.Common.DbTransaction).transaction'></a>

`transaction` [System\.Data\.Common\.DbTransaction](https://learn.microsoft.com/en-us/dotnet/api/system.data.common.dbtransaction 'System\.Data\.Common\.DbTransaction')

A running transaction on an open connection\.

Implements [UseTransaction\(DbTransaction\)](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbTransactionReceiver.UseTransaction.X55UR3QIGFNOL3N1ZZ03HW0G.md 'Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.UseTransaction\(System\.Data\.Common\.DbTransaction\)')

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
Thrown when [transaction](CatDbSession.Cat.Dapper.Abstractions.ICatDbTransactionReceiver.UseTransaction.NWFCG7YTOYODD2BA5ETBKEVT9.md#Cat.Dapper.CatDbSession.Cat.Dapper.Abstractions.ICatDbTransactionReceiver.UseTransaction(System.Data.Common.DbTransaction).transaction 'Cat\.Dapper\.CatDbSession\.Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver\.UseTransaction\(System\.Data\.Common\.DbTransaction\)\.transaction') is `null`\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Thrown when the transaction has no connection any more\.

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Thrown when a transaction is already running on the session\.