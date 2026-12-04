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

## CatInboxInterceptor\<TDbContext\>\.TransactionRolledBack\(DbTransaction, TransactionEndEventData\) Method

```csharp
public void TransactionRolledBack(System.Data.Common.DbTransaction transaction, Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData eventData);
```
#### Parameters

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.TransactionRolledBack(System.Data.Common.DbTransaction,Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData).transaction'></a>

`transaction` [System\.Data\.Common\.DbTransaction](https://learn.microsoft.com/en-us/dotnet/api/system.data.common.dbtransaction 'System\.Data\.Common\.DbTransaction')

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.TransactionRolledBack(System.Data.Common.DbTransaction,Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData).eventData'></a>

`eventData` [Microsoft\.EntityFrameworkCore\.Diagnostics\.TransactionEndEventData](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.transactionendeventdata 'Microsoft\.EntityFrameworkCore\.Diagnostics\.TransactionEndEventData')

Implements [TransactionRolledBack\(DbTransaction, TransactionEndEventData\)](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.idbtransactioninterceptor.transactionrolledback#microsoft-entityframeworkcore-diagnostics-idbtransactioninterceptor-transactionrolledback(system-data-common-dbtransaction-microsoft-entityframeworkcore-diagnostics-transactionendeventdata) 'Microsoft\.EntityFrameworkCore\.Diagnostics\.IDbTransactionInterceptor\.TransactionRolledBack\(System\.Data\.Common\.DbTransaction,Microsoft\.EntityFrameworkCore\.Diagnostics\.TransactionEndEventData\)')