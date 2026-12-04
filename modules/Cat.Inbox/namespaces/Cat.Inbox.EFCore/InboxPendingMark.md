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

## InboxPendingMark Class

The mark of one handling that is not saved yet\. The EF Core store puts it in the open [CatInboxHandling](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxHandling.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling'),
and the interceptor adds it to the first save of the work\. Every change goes through a lock, because a handler can run work in parallel\.

```csharp
internal sealed class InboxPendingMark
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → InboxPendingMark

### Remarks
A transaction is known by the `TransactionId` of EF Core, never by the ADO\.NET object\. Npgsql reuses one transaction object per connection,
so the commit of a later transaction would look like the commit of an earlier one\.

| Constructors | |
| :--- | :--- |
| [InboxPendingMark\(Slot, Type, string, string, string\)](InboxPendingMark..ctor.LTETI2IA1GHZZG5GIPD1W9ECB.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.InboxPendingMark\(Cat\.Inbox\.Abstractions\.CatInboxHandling\.Slot, System\.Type, string, string, string\)') | |

| Fields | |
| :--- | :--- |
| [\_carrier](InboxPendingMark._carrier.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.\_carrier') | |
| [\_slot](InboxPendingMark._slot.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.\_slot') | |
| [\_state](InboxPendingMark._state.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.\_state') | |
| [\_transactionId](InboxPendingMark._transactionId.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.\_transactionId') | |

| Properties | |
| :--- | :--- |
| [ContextType](InboxPendingMark.ContextType.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.ContextType') | The context type of the store\. Only a save of this type carries the mark\. |
| [Current](InboxPendingMark.Current.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.Current') | The mark of the open handling of the current flow, or null\. |
| [MessageId](InboxPendingMark.MessageId.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.MessageId') | |
| [MessageType](InboxPendingMark.MessageType.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.MessageType') | |
| [State](InboxPendingMark.State.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.State') | What the mark is doing right now\. A transaction that ended without a commit puts a carried mark back to pending\. |
| [Token](InboxPendingMark.Token.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.Token') | The token of the claim\. The save of the mark only lands on a row that still carries it\. |

| Methods | |
| :--- | :--- |
| [AwaitsCommitOf\(Nullable&lt;Guid&gt;\)](InboxPendingMark.AwaitsCommitOf.8S84UKO5WT5T504CYFHO2ODK9.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.AwaitsCommitOf\(System\.Nullable\<System\.Guid\>\)') | True when the mark waits for the commit of this transaction\. |
| [BackToPending\(\)](InboxPendingMark.BackToPending().md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.BackToPending\(\)') | |
| [CarryFailed\(DbContext\)](InboxPendingMark.CarryFailed.MDTFGY10G1TG3BMDMMTG0A2N2.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.CarryFailed\(Microsoft\.EntityFrameworkCore\.DbContext\)') | The save of the carrier failed or was cancelled, so the database rolled the mark back\. |
| [CarrySucceeded\(DbContext\)](InboxPendingMark.CarrySucceeded.U2LCMSF2GFULHLD80HIZTNRP8.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.CarrySucceeded\(Microsoft\.EntityFrameworkCore\.DbContext\)') | The save of the carrier succeeded\. Inside a transaction the mark only counts as saved after the commit\. |
| [Close\(\)](InboxPendingMark.Close().md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.Close\(\)') | Ends the mark, so no later save carries it\. The caller saves the mark itself when it was not saved\. |
| [Committed\(Guid\)](InboxPendingMark.Committed.QG77MML740806JKKX3LL2OY48.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.Committed\(System\.Guid\)') | A transaction committed\. When it holds the mark, the mark is saved\. |
| [IsCarriedBy\(DbContext\)](InboxPendingMark.IsCarriedBy.ET8XVSE5R2A5E8RSFQJ7CX294.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.IsCarriedBy\(Microsoft\.EntityFrameworkCore\.DbContext\)') | True when this context carries the mark in the save that runs right now\. |
| [IsStillOpen\(\)](InboxPendingMark.IsStillOpen().md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.IsStillOpen\(\)') | |
| [Resolve\(\)](InboxPendingMark.Resolve().md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.Resolve\(\)') | |
| [RolledBack\(Guid\)](InboxPendingMark.RolledBack.J85R3R02WG1PUVSTAID7MGP37.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.RolledBack\(System\.Guid\)') | A transaction rolled back\. When it holds the mark, or would hold it, the mark goes back to pending\. |
| [TryStartCarry\(DbContext, Nullable&lt;Guid&gt;\)](InboxPendingMark.TryStartCarry.XQV511OKTNWZHM8K2TCPXCRI9.md 'Cat\.Inbox\.EFCore\.InboxPendingMark\.TryStartCarry\(Microsoft\.EntityFrameworkCore\.DbContext, System\.Nullable\<System\.Guid\>\)') | Claims the right to carry the mark in this save\. Only one save at a time can hold it\. |
