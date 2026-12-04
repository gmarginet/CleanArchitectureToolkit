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
  
##### >> [Cat\.Inbox\.Abstractions Assembly](index.md 'index') >> [Cat\.Inbox\.Abstractions Namespace](Cat.Inbox.Abstractions.md 'Cat\.Inbox\.Abstractions')

## ICatInboxStore Interface

Remembers which messages or calls the service handled\. The receiver of `Cat.EventProcessor` and the endpoint filter
of `Cat.Inbox.AspNetCore` call it\. The store works on the context of the current scope, the same one the handler uses\.

```csharp
public interface ICatInboxStore
```

### Remarks

Before the work, the caller claims the row with [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](ICatInboxStore.ClaimAsync.HJZDSESP68Y387N30KLHMVUE6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ClaimAsync\(string, string, string, System\.Nullable\<System\.TimeSpan\>, System\.Threading\.CancellationToken\)'), in a save of its own. A second copy of the message
then fails on the key, so the work never runs twice at the same moment. [MarkHandled\(string\)](ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(string\)') changes the claimed row to handled
without a save. Inside an open [CatInboxHandling](CatInboxHandling.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling'), the first save of the work commits the mark with it, also in a scope of its own.
After a failure the caller releases the row with [ReleaseAsync\(string, string, CancellationToken\)](ICatInboxStore.ReleaseAsync.RWE8GQ7VY78EITGRQI4XS7LZ6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ReleaseAsync\(string, string, System\.Threading\.CancellationToken\)'), so a retry runs.

A handler saves once, or in one transaction. A handler that saves part of its work and fails afterwards runs that part again on the retry.

| Methods | |
| :--- | :--- |
| [Add\(string, string\)](ICatInboxStore.Add.U5V1EPHTLIOR0PP9HU7E6POH5.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.Add\(string, string\)') | Adds the message to the inbox as handled, without a claim\. It does not save by itself\. The `SaveChanges` of the handler saves it with the work\. Use it in a handler of your own that checks [ExistsAsync\(string, CancellationToken\)](ICatInboxStore.ExistsAsync.NC4ZVEIUW9TNMFK0HOYNLR8L8.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ExistsAsync\(string, System\.Threading\.CancellationToken\)') first\. The receiver and the endpoint filter claim instead\. |
| [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](ICatInboxStore.ClaimAsync.HJZDSESP68Y387N30KLHMVUE6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ClaimAsync\(string, string, string, System\.Nullable\<System\.TimeSpan\>, System\.Threading\.CancellationToken\)') | Claims the message before the work, in a save of its own\. The row is marked as running and stays tracked, so [MarkHandled\(string\)](ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(string\)') can change it afterwards\. |
| [DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\)](ICatInboxStore.DeleteOlderThanAsync.ZSNZ2XNKS2TRPMDQ6MEZAWH6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.DeleteOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the rows that were handled or claimed before the given time, the oldest first, in batches\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\. Keep a row at least as long as the bus can still deliver the same message again\. |
| [ExistsAsync\(string, CancellationToken\)](ICatInboxStore.ExistsAsync.NC4ZVEIUW9TNMFK0HOYNLR8L8.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ExistsAsync\(string, System\.Threading\.CancellationToken\)') | Tells whether the message was handled before\. A row that a copy claimed and did not mark as handled yet does not count\. |
| [MarkHandled\(string\)](ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(string\)') | Changes the row that this scope claimed or took over to handled\. It does not save\. Inside an open [CatInboxHandling](CatInboxHandling.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling'), a store that supports it hands the mark to the first save of the work, in any scope\. Otherwise the next `SaveChanges` on the context of this scope commits it\. The mark only lands on a row that still carries the token of the claim, so a save after another copy took the claim over fails\. |
| [ReleaseAsync\(string, string, CancellationToken\)](ICatInboxStore.ReleaseAsync.RWE8GQ7VY78EITGRQI4XS7LZ6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ReleaseAsync\(string, string, System\.Threading\.CancellationToken\)') | Releases the claim after a failed handling, so a retry can take it over\. It runs at once, with its own statement\. A row that the save of the handler already marked as handled goes back to running\. Only a row that still carries the given token changes\. |
| [SavePendingAsync\(CancellationToken\)](ICatInboxStore.SavePendingAsync.SKK2NPURA5X25SMBANI16PRK5.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.SavePendingAsync\(System\.Threading\.CancellationToken\)') | Saves a row of [Add\(string, string\)](ICatInboxStore.Add.U5V1EPHTLIOR0PP9HU7E6POH5.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.Add\(string, string\)') or a mark of [MarkHandled\(string\)](ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(string\)') that is still not saved, such as after a handler that saves nothing\. A mark that went out with the work is not saved again\. The receiver and the endpoint filter call it only after a success\. A store on a unit of work also saves the other changes that are still pending in it, such as an outbox row\. |
| [TakeOverAsync\(string, string, Nullable&lt;TimeSpan&gt;, CatInboxTakeOverRule, CancellationToken\)](ICatInboxStore.TakeOverAsync.S8QFU4HWEOFKK56KU12UNCLJ3.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.TakeOverAsync\(string, string, System\.Nullable\<System\.TimeSpan\>, Cat\.Inbox\.Abstractions\.CatInboxTakeOverRule, System\.Threading\.CancellationToken\)') | Takes over the claim of a row that [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](ICatInboxStore.ClaimAsync.HJZDSESP68Y387N30KLHMVUE6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ClaimAsync\(string, string, string, System\.Nullable\<System\.TimeSpan\>, System\.Threading\.CancellationToken\)') could not claim, in one update, so only one copy gets it\. A row that a failed handling released is taken first\. The row stays tracked afterwards, as after a claim\. |
