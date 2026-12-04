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
  
##### >> [Cat\.Inbox\.EFCore Assembly](index.md 'index') >> [Cat\.Inbox\.EFCore Namespace](Cat.Inbox.EFCore.md 'Cat\.Inbox\.EFCore')

## CatInboxInterceptor\<TDbContext\> Class

Adds the pending mark of the inbox to the first save of the work, in any scope of the handling, so the work and the mark commit together\.
It also follows the transaction of that save, so a mark inside a transaction only counts as saved after the commit\.

```csharp
internal sealed class CatInboxInterceptor<TDbContext> : Microsoft.EntityFrameworkCore.Diagnostics.ISaveChangesInterceptor, Microsoft.EntityFrameworkCore.Diagnostics.IInterceptor, Microsoft.EntityFrameworkCore.Diagnostics.IDbTransactionInterceptor
    where TDbContext : Microsoft.EntityFrameworkCore.DbContext
```
#### Type parameters

<a name='Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.TDbContext'></a>

`TDbContext`

The context type of the inbox store\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatInboxInterceptor\<TDbContext\>

Implements [Microsoft\.EntityFrameworkCore\.Diagnostics\.ISaveChangesInterceptor](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.isavechangesinterceptor 'Microsoft\.EntityFrameworkCore\.Diagnostics\.ISaveChangesInterceptor'), [Microsoft\.EntityFrameworkCore\.Diagnostics\.IInterceptor](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.iinterceptor 'Microsoft\.EntityFrameworkCore\.Diagnostics\.IInterceptor'), [Microsoft\.EntityFrameworkCore\.Diagnostics\.IDbTransactionInterceptor](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.diagnostics.idbtransactioninterceptor 'Microsoft\.EntityFrameworkCore\.Diagnostics\.IDbTransactionInterceptor')

### Remarks

A context that tracks the inbox row itself, such as the one of the receiver, commits the mark with its own save. Every other context
of the type [TDbContext](CatInboxInterceptor_TDbContext_.md#Cat.Inbox.EFCore.CatInboxInterceptor_TDbContext_.TDbContext 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.TDbContext') gets a stub of the row with the token of the claim, so the save fails when another copy took
the claim over.

No save carries the mark while a [CatInboxHold](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxHold.md 'Cat\.Inbox\.Abstractions\.CatInboxHold') or a `TransactionScope` is open. A save after the mark went out logs a warning,
unless it runs inside the transaction that holds the mark.

| Constructors | |
| :--- | :--- |
| [CatInboxInterceptor\(ILoggerFactory\)](CatInboxInterceptor_TDbContext_..ctor.IQMY2DRSZO99FURDA5DO0N878.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.CatInboxInterceptor\(Microsoft\.Extensions\.Logging\.ILoggerFactory\)') | |

| Fields | |
| :--- | :--- |
| [\_heldBack](CatInboxInterceptor_TDbContext_._heldBack.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.\_heldBack') | |
| [\_logger](CatInboxInterceptor_TDbContext_._logger.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.\_logger') | |
| [\_stubs](CatInboxInterceptor_TDbContext_._stubs.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.\_stubs') | |

| Methods | |
| :--- | :--- |
| [AfterSave\(DbContext, bool\)](CatInboxInterceptor_TDbContext_.AfterSave.B1N3BVCZ2GXLDXPM5GT0BCEXE.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.AfterSave\(Microsoft\.EntityFrameworkCore\.DbContext, bool\)') | |
| [AfterTheMark\(DbContext, InboxPendingMark, EntityEntry&lt;CatInboxMessage&gt;, Nullable&lt;Guid&gt;\)](CatInboxInterceptor_TDbContext_.AfterTheMark.GIN0J2F5EMPN71GFD5EDTDOY6.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.AfterTheMark\(Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Inbox\.EFCore\.InboxPendingMark, Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry\<Cat\.Inbox\.EFCore\.CatInboxMessage\>, System\.Nullable\<System\.Guid\>\)') | |
| [BeforeSave\(DbContext\)](CatInboxInterceptor_TDbContext_.BeforeSave.J6W9BYU1TM87KDXEUSHT85E33.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.BeforeSave\(Microsoft\.EntityFrameworkCore\.DbContext\)') | |
| [HoldBack\(DbContext, EntityEntry&lt;CatInboxMessage&gt;\)](CatInboxInterceptor_TDbContext_.HoldBack.YSB2R04TLT8YZ0T80QXU6UCW6.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HoldBack\(Microsoft\.EntityFrameworkCore\.DbContext, Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry\<Cat\.Inbox\.EFCore\.CatInboxMessage\>\)') | |
| [RestoreHeldBack\(DbContext\)](CatInboxInterceptor_TDbContext_.RestoreHeldBack.K6R2E03WQEH5Q3A5DBCSOHEED.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.RestoreHeldBack\(Microsoft\.EntityFrameworkCore\.DbContext\)') | |
| [SaveChangesCanceled\(DbContextEventData\)](CatInboxInterceptor_TDbContext_.SaveChangesCanceled.F0SE901GC0Q84KKAE3VN9Z0L7.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SaveChangesCanceled\(Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextEventData\)') | |
| [SaveChangesCanceledAsync\(DbContextEventData, CancellationToken\)](CatInboxInterceptor_TDbContext_.SaveChangesCanceledAsync.CS50O0W3RE7X8TPEBXZGBJ9KB.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SaveChangesCanceledAsync\(Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextEventData, System\.Threading\.CancellationToken\)') | |
| [SaveChangesFailed\(DbContextErrorEventData\)](CatInboxInterceptor_TDbContext_.SaveChangesFailed.DXDFW86QVQPLNXSFXV3XLIJ2.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SaveChangesFailed\(Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextErrorEventData\)') | |
| [SaveChangesFailedAsync\(DbContextErrorEventData, CancellationToken\)](CatInboxInterceptor_TDbContext_.SaveChangesFailedAsync.7A083G1DXL5N01HMWSZZZTVU1.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SaveChangesFailedAsync\(Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextErrorEventData, System\.Threading\.CancellationToken\)') | |
| [SavedChanges\(SaveChangesCompletedEventData, int\)](CatInboxInterceptor_TDbContext_.SavedChanges.SJN0RCNWK3PHGG6AQTS7VH7IC.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SavedChanges\(Microsoft\.EntityFrameworkCore\.Diagnostics\.SaveChangesCompletedEventData, int\)') | |
| [SavedChangesAsync\(SaveChangesCompletedEventData, int, CancellationToken\)](CatInboxInterceptor_TDbContext_.SavedChangesAsync.2VBT46TU5RAVLCZHP4VZUP7O3.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SavedChangesAsync\(Microsoft\.EntityFrameworkCore\.Diagnostics\.SaveChangesCompletedEventData, int, System\.Threading\.CancellationToken\)') | |
| [SavingChanges\(DbContextEventData, InterceptionResult&lt;int&gt;\)](CatInboxInterceptor_TDbContext_.SavingChanges.5KQGDZ90XB0C58HP2VT5A54I6.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SavingChanges\(Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextEventData, Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult\<int\>\)') | |
| [SavingChangesAsync\(DbContextEventData, InterceptionResult&lt;int&gt;, CancellationToken\)](CatInboxInterceptor_TDbContext_.SavingChangesAsync.SVLB9SRSGJEARQBEY96QKXJ3E.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.SavingChangesAsync\(Microsoft\.EntityFrameworkCore\.Diagnostics\.DbContextEventData, Microsoft\.EntityFrameworkCore\.Diagnostics\.InterceptionResult\<int\>, System\.Threading\.CancellationToken\)') | |
| [StartCarry\(DbContext, InboxPendingMark, EntityEntry&lt;CatInboxMessage&gt;, Nullable&lt;Guid&gt;\)](CatInboxInterceptor_TDbContext_.StartCarry.L6VOYXPMD6R60US5XT1SHBN44.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.StartCarry\(Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Inbox\.EFCore\.InboxPendingMark, Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry\<Cat\.Inbox\.EFCore\.CatInboxMessage\>, System\.Nullable\<System\.Guid\>\)') | |
| [TransactionCommitted\(DbTransaction, TransactionEndEventData\)](CatInboxInterceptor_TDbContext_.TransactionCommitted.NWGIWIU3FR8P5LNQ19JBSO467.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.TransactionCommitted\(System\.Data\.Common\.DbTransaction, Microsoft\.EntityFrameworkCore\.Diagnostics\.TransactionEndEventData\)') | |
| [TransactionCommittedAsync\(DbTransaction, TransactionEndEventData, CancellationToken\)](CatInboxInterceptor_TDbContext_.TransactionCommittedAsync.DHAIJZ59ISF775UMY4DM2EXY9.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.TransactionCommittedAsync\(System\.Data\.Common\.DbTransaction, Microsoft\.EntityFrameworkCore\.Diagnostics\.TransactionEndEventData, System\.Threading\.CancellationToken\)') | |
| [TransactionRolledBack\(DbTransaction, TransactionEndEventData\)](CatInboxInterceptor_TDbContext_.TransactionRolledBack.9LM2C83DVGXQDRL9Q3SZF8W59.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.TransactionRolledBack\(System\.Data\.Common\.DbTransaction, Microsoft\.EntityFrameworkCore\.Diagnostics\.TransactionEndEventData\)') | |
| [TransactionRolledBackAsync\(DbTransaction, TransactionEndEventData, CancellationToken\)](CatInboxInterceptor_TDbContext_.TransactionRolledBackAsync.FKK0WGMJ3DP13FNVSJKLWOR6D.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.TransactionRolledBackAsync\(System\.Data\.Common\.DbTransaction, Microsoft\.EntityFrameworkCore\.Diagnostics\.TransactionEndEventData, System\.Threading\.CancellationToken\)') | |
