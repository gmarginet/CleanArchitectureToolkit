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

## EfCoreInboxStore\<TDbContext\> Class

[ICatInboxStore](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore') on a `DbContext` of the service\.

```csharp
internal sealed class EfCoreInboxStore<TDbContext> : Cat.Inbox.Abstractions.ICatInboxStore
    where TDbContext : Microsoft.EntityFrameworkCore.DbContext
```
#### Type parameters

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.TDbContext'></a>

`TDbContext`

The context that holds the inbox table, see [AddCatInbox\(this ModelBuilder\)](ModelBuilderExtensions.AddCatInbox.63AAC2LQWDZDZ9K1VLGFR1HHB.md 'Cat\.Inbox\.EFCore\.ModelBuilderExtensions\.AddCatInbox\(this Microsoft\.EntityFrameworkCore\.ModelBuilder\)')\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → EfCoreInboxStore\<TDbContext\>

Implements [ICatInboxStore](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore')

| Constructors | |
| :--- | :--- |
| [EfCoreInboxStore\(TDbContext\)](EfCoreInboxStore_TDbContext_..ctor.3NDP0LCS64OG6ENCMLJ8E9S0F.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.EfCoreInboxStore\(TDbContext\)') | Creates the store\. |

| Fields | |
| :--- | :--- |
| [DeleteChunkSize](EfCoreInboxStore_TDbContext_.DeleteChunkSize.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.DeleteChunkSize') | The most rows that one statement of the cleanup deletes\. It stays far under the 5000 locks where SQL Server locks the whole table\. |
| [NoExpiry](EfCoreInboxStore_TDbContext_.NoExpiry.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.NoExpiry') | |
| [ReleasedAt](EfCoreInboxStore_TDbContext_.ReleasedAt.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.ReleasedAt') | |
| [\_dbContext](EfCoreInboxStore_TDbContext_._dbContext.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.\_dbContext') | |
| [\_mark](EfCoreInboxStore_TDbContext_._mark.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.\_mark') | |

| Properties | |
| :--- | :--- |
| [Messages](EfCoreInboxStore_TDbContext_.Messages.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.Messages') | |

| Methods | |
| :--- | :--- |
| [Add\(string, string\)](EfCoreInboxStore_TDbContext_.Add.8520AR5FQZLUJWHGWT5HKWALE.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.Add\(string, string\)') | Adds the message to the inbox as handled, without a claim\. It does not save by itself\. The `SaveChanges` of the handler saves it with the work\. Use it in a handler of your own that checks [ExistsAsync\(string, CancellationToken\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.ExistsAsync.NC4ZVEIUW9TNMFK0HOYNLR8L8.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ExistsAsync\(System\.String,System\.Threading\.CancellationToken\)') first\. The receiver and the endpoint filter claim instead\. |
| [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](EfCoreInboxStore_TDbContext_.ClaimAsync.5LAIO7I0TIA4WPKHMKX0SQ4K8.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.ClaimAsync\(string, string, string, System\.Nullable\<System\.TimeSpan\>, System\.Threading\.CancellationToken\)') | Claims the message before the work, in a save of its own\. The row is marked as running and stays tracked, so [MarkHandled\(string\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(System\.String\)') can change it afterwards\. |
| [DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\)](EfCoreInboxStore_TDbContext_.DeleteOlderThanAsync.T3H8ACNC0L2Q4VN44IF79SNQ3.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.DeleteOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the rows that were handled or claimed before the given time, the oldest first, in batches\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\. Keep a row at least as long as the bus can still deliver the same message again\. |
| [DetachTracked\(string\)](EfCoreInboxStore_TDbContext_.DetachTracked.QDSX7H0KHUAI055I89IYQAQW4.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.DetachTracked\(string\)') | |
| [ExistsAsync\(string, CancellationToken\)](EfCoreInboxStore_TDbContext_.ExistsAsync.M8IPLW4QKNSR7KJUJ5UH2QKF1.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.ExistsAsync\(string, System\.Threading\.CancellationToken\)') | Tells whether the message was handled before\. A row that a copy claimed and did not mark as handled yet does not count\. |
| [ExpiryOf\(DateTimeOffset, Nullable&lt;TimeSpan&gt;\)](EfCoreInboxStore_TDbContext_.ExpiryOf.5XMWV42XVQKXS18EBR436ZW03.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.ExpiryOf\(System\.DateTimeOffset, System\.Nullable\<System\.TimeSpan\>\)') | |
| [MarkHandled\(string\)](EfCoreInboxStore_TDbContext_.MarkHandled.SPJCERQHZAM7W152VKSBCZ7W8.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.MarkHandled\(string\)') | Changes the row that this scope claimed or took over to handled\. It does not save\. Inside an open [CatInboxHandling](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxHandling.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling'), a store that supports it hands the mark to the first save of the work, in any scope\. Otherwise the next `SaveChanges` on the context of this scope commits it\. The mark only lands on a row that still carries the token of the claim, so a save after another copy took the claim over fails\. |
| [PutMarkInTheContext\(InboxPendingMark\)](EfCoreInboxStore_TDbContext_.PutMarkInTheContext.80DSX2D1BR04P1LZ31ZE2G1I1.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.PutMarkInTheContext\(Cat\.Inbox\.EFCore\.InboxPendingMark\)') | |
| [ReleaseAsync\(string, string, CancellationToken\)](EfCoreInboxStore_TDbContext_.ReleaseAsync.G3CMOU8RLALYT6S11PPW0FN33.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.ReleaseAsync\(string, string, System\.Threading\.CancellationToken\)') | Releases the claim after a failed handling, so a retry can take it over\. It runs at once, with its own statement\. A row that the save of the handler already marked as handled goes back to running\. Only a row that still carries the given token changes\. |
| [SavePendingAsync\(CancellationToken\)](EfCoreInboxStore_TDbContext_.SavePendingAsync.AZPNZZ0790L4NL6HUWKL14DB4.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.SavePendingAsync\(System\.Threading\.CancellationToken\)') | Saves a row of [Add\(string, string\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.Add.U5V1EPHTLIOR0PP9HU7E6POH5.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.Add\(System\.String,System\.String\)') or a mark of [MarkHandled\(string\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(System\.String\)') that is still not saved, such as after a handler that saves nothing\. A mark that went out with the work is not saved again\. The receiver and the endpoint filter call it only after a success\. A store on a unit of work also saves the other changes that are still pending in it, such as an outbox row\. |
| [TakeOverAsync\(string, string, Nullable&lt;TimeSpan&gt;, CatInboxTakeOverRule, CancellationToken\)](EfCoreInboxStore_TDbContext_.TakeOverAsync.G69ICDEL4HPTKI9PKLG7YIZQ9.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.TakeOverAsync\(string, string, System\.Nullable\<System\.TimeSpan\>, Cat\.Inbox\.Abstractions\.CatInboxTakeOverRule, System\.Threading\.CancellationToken\)') | Takes over the claim of a row that [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.ClaimAsync.HJZDSESP68Y387N30KLHMVUE6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ClaimAsync\(System\.String,System\.String,System\.String,System\.Nullable\{System\.TimeSpan\},System\.Threading\.CancellationToken\)') could not claim, in one update, so only one copy gets it\. A row that a failed handling released is taken first\. The row stays tracked afterwards, as after a claim\. |
| [TakeOverExpiredAsync\(string, string, Nullable&lt;TimeSpan&gt;, DateTimeOffset, CancellationToken\)](EfCoreInboxStore_TDbContext_.TakeOverExpiredAsync.QFE4KILVHJL01VZJ11RLJ3DSC.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.TakeOverExpiredAsync\(string, string, System\.Nullable\<System\.TimeSpan\>, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | |
| [ThrowWhenOtherChangesArePending\(string\)](EfCoreInboxStore_TDbContext_.ThrowWhenOtherChangesArePending.UZPU2UYPFYY84HGGQ7FL5RGC6.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.ThrowWhenOtherChangesArePending\(string\)') | |
| [TrackAsync\(string, string, CatInboxTakeOverResult, CancellationToken\)](EfCoreInboxStore_TDbContext_.TrackAsync.ZJCRXLJEKXGWI0GN58ZKX0WOA.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>\.TrackAsync\(string, string, Cat\.Inbox\.Abstractions\.CatInboxTakeOverResult, System\.Threading\.CancellationToken\)') | |
