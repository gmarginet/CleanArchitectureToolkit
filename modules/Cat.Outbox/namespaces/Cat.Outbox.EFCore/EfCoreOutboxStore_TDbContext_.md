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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.OUTBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Outbox\.EFCore Assembly](index.md 'index') >> [Cat\.Outbox\.EFCore Namespace](Cat.Outbox.EFCore.md 'Cat\.Outbox\.EFCore')

## EfCoreOutboxStore\<TDbContext\> Class

[ICatOutboxStore](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore') on a `DbContext` of the service\.

```csharp
internal sealed class EfCoreOutboxStore<TDbContext> : Cat.Outbox.Abstractions.ICatOutboxStore, System.IDisposable
    where TDbContext : Microsoft.EntityFrameworkCore.DbContext
```
#### Type parameters

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.TDbContext'></a>

`TDbContext`

The context that holds the outbox tables, see [AddCatOutbox\(this ModelBuilder\)](ModelBuilderExtensions.AddCatOutbox.4MBVYQYL34QU6L00E6KOBZ401.md 'Cat\.Outbox\.EFCore\.ModelBuilderExtensions\.AddCatOutbox\(this Microsoft\.EntityFrameworkCore\.ModelBuilder\)')\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → EfCoreOutboxStore\<TDbContext\>

Implements [ICatOutboxStore](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')

| Constructors | |
| :--- | :--- |
| [EfCoreOutboxStore\(TDbContext, ILogger&lt;EfCoreOutboxStore&lt;TDbContext&gt;&gt;\)](EfCoreOutboxStore_TDbContext_..ctor.8SLLNFRMVIOFGQJTGG4TMQBY1.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.EfCoreOutboxStore\(TDbContext, Microsoft\.Extensions\.Logging\.ILogger\<Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\>\)') | Creates the store\. |

| Fields | |
| :--- | :--- |
| [DeleteChunkSize](EfCoreOutboxStore_TDbContext_.DeleteChunkSize.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.DeleteChunkSize') | The most rows that one statement of the cleanup deletes\. |
| [DiagnosticIdProperty](EfCoreOutboxStore_TDbContext_.DiagnosticIdProperty.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.DiagnosticIdProperty') | |
| [ReleasedAt](EfCoreOutboxStore_TDbContext_.ReleasedAt.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.ReleasedAt') | |
| [\_dbContext](EfCoreOutboxStore_TDbContext_._dbContext.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.\_dbContext') | |
| [\_logger](EfCoreOutboxStore_TDbContext_._logger.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.\_logger') | |

| Properties | |
| :--- | :--- |
| [Messages](EfCoreOutboxStore_TDbContext_.Messages.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.Messages') | |

| Methods | |
| :--- | :--- |
| [AddAsync\(CatOutgoingMessage, CancellationToken\)](EfCoreOutboxStore_TDbContext_.AddAsync.HT2EO1HIC3AJRPB40QLF0OS99.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.AddAsync\(Cat\.Messaging\.Abstractions\.CatOutgoingMessage, System\.Threading\.CancellationToken\)') | Adds a message to the outbox\. It does not save by itself\. The unit of work that saves the data saves the message too, which is the whole point of the outbox\. |
| [CurrentTraceParent\(\)](EfCoreOutboxStore_TDbContext_.CurrentTraceParent().md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.CurrentTraceParent\(\)') | |
| [Cut\(string\)](EfCoreOutboxStore_TDbContext_.Cut.T2J6NZPGQY6WKN7B352NF5R3A.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.Cut\(string\)') | |
| [DeleteFailedOlderThanAsync\(DateTimeOffset, CancellationToken\)](EfCoreOutboxStore_TDbContext_.DeleteFailedOlderThanAsync.9AEY06DWUMIBW2FL8VXBI0WMC.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.DeleteFailedOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the rows that failed before the given time\. Nothing else deletes a failed row\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job, after the time you give your support team to look at a failed message\. A failed row holds the body and the properties of the message, so this is also how you stop keeping them\. |
| [DeleteInChunksAsync\(IQueryable&lt;CatOutboxMessage&gt;, CancellationToken\)](EfCoreOutboxStore_TDbContext_.DeleteInChunksAsync.4JZN80HK5ZTJQQWP7SSPUXJU2.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.DeleteInChunksAsync\(System\.Linq\.IQueryable\<Cat\.Outbox\.EFCore\.CatOutboxMessage\>, System\.Threading\.CancellationToken\)') | |
| [DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\)](EfCoreOutboxStore_TDbContext_.DeleteOlderThanAsync.3LIVI73XW5QKKG1K5MPBP9AVC.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.DeleteOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the rows that were sent before the given time\. A row that is pending or failed is never deleted\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\. Keep a sent row for a while, so you can still look up a message that went missing\. |
| [Dispose\(\)](EfCoreOutboxStore_TDbContext_.Dispose().md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.Dispose\(\)') | Logs a warning for every outbox row that the scope added and did not save\. Such a message is never sent\. The scope disposes the store before the context the store depends on, so the context still knows the rows\. |
| [GetFailedAsync\(int, int, CancellationToken\)](EfCoreOutboxStore_TDbContext_.GetFailedAsync.C3Z7A5SRBFQZANISAIFMXXG6C.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.GetFailedAsync\(int, int, System\.Threading\.CancellationToken\)') | Gets the failed messages, the oldest failure first\. Use it for an admin endpoint or a support screen\. Rows with the same failed time come in the order of their ID, so the pages do not overlap\. |
| [GetPendingAsync\(int, CatOutboxOrderScope, DateTimeOffset, CancellationToken\)](EfCoreOutboxStore_TDbContext_.GetPendingAsync.MUV17TH31NN0F6U84ER2MMPY1.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Gets the pending messages that may be sent now, oldest first\. It leaves out a row whose next try is later than [now](EfCoreOutboxStore_TDbContext_.GetPendingAsync.MUV17TH31NN0F6U84ER2MMPY1.md#Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).now 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)\.now')\. It also leaves out a row when an older pending row of the same key failed at least once, so the order of the key is kept\. The key depends on [orderScope](EfCoreOutboxStore_TDbContext_.GetPendingAsync.MUV17TH31NN0F6U84ER2MMPY1.md#Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).orderScope 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)\.orderScope'): the entity and the session, the whole outbox, or no key at all\. A row that cannot be turned into a message comes back with its [ReadError](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxItem.ReadError.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.ReadError') set, and the store does not throw\. |
| [GetRetryingAsync\(int, int, CancellationToken\)](EfCoreOutboxStore_TDbContext_.GetRetryingAsync.DNRLFIYUDJ9D94WGNA1OUF6CB.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.GetRetryingAsync\(int, int, System\.Threading\.CancellationToken\)') | Gets the pending messages that failed at least once and that the sender still tries, the oldest first\. A blocked key shows up here, also when `MaxAttempts` is null and the row never fails for good\. Rows with the same stored time come in the order of their ID, so the pages do not overlap\. |
| [MarkFailedAsync\(Guid, string, DateTimeOffset, CancellationToken\)](EfCoreOutboxStore_TDbContext_.MarkFailedAsync.4WN7YH6ICZ5DY8IPATMCYP9S2.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.MarkFailedAsync\(System\.Guid, string, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Marks a message as failed, so the sender stops trying it\. It adds one to the attempt count and keeps the error\. The row stops holding back the rows behind it\. It saves at once\. |
| [MarkSentAsync\(Guid, CancellationToken\)](EfCoreOutboxStore_TDbContext_.MarkSentAsync.HBS768ERW4P09XF58QW3R4W0F.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.MarkSentAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Marks a message as sent and saves that\. |
| [ReadProperties\(CatOutboxMessage\)](EfCoreOutboxStore_TDbContext_.ReadProperties.2HPN4I9SUMFFXRDWF4576L15C.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.ReadProperties\(Cat\.Outbox\.EFCore\.CatOutboxMessage\)') | |
| [RecordFailedAttemptAsync\(Guid, string, DateTimeOffset, CancellationToken\)](EfCoreOutboxStore_TDbContext_.RecordFailedAttemptAsync.BJZJRF4KWE2A1HJ5BZAGC8125.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.RecordFailedAttemptAsync\(System\.Guid, string, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Records a failed try that is tried again later\. It adds one to the attempt count, keeps the error and sets the time of the next try\. It saves at once\. |
| [ReleaseLeaseAsync\(string, CancellationToken\)](EfCoreOutboxStore_TDbContext_.ReleaseLeaseAsync.1R3W9P7H39QGKQAB09WPOCX88.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.ReleaseLeaseAsync\(string, System\.Threading\.CancellationToken\)') | Gives the lease back when the sender stops, so another instance can take over at once\. It does nothing when another sender holds it\. |
| [RetryAllFailedAsync\(CancellationToken\)](EfCoreOutboxStore_TDbContext_.RetryAllFailedAsync.AHP3Q609MTR3AUNEPBQKO39GC.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.RetryAllFailedAsync\(System\.Threading\.CancellationToken\)') | Sends every failed message again, for example after a long outage of the bus\. It works like [RetryFailedAsync\(Guid, CancellationToken\)](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.RetryFailedAsync.U5MMJBVX5WXRL09KVUMDMNPK2.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.RetryFailedAsync\(System\.Guid,System\.Threading\.CancellationToken\)') for each row\. |
| [RetryAsync\(IQueryable&lt;CatOutboxMessage&gt;, CancellationToken\)](EfCoreOutboxStore_TDbContext_.RetryAsync.XCSSZI4Z0OUVZKZEXGFENUETB.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.RetryAsync\(System\.Linq\.IQueryable\<Cat\.Outbox\.EFCore\.CatOutboxMessage\>, System\.Threading\.CancellationToken\)') | |
| [RetryFailedAsync\(Guid, CancellationToken\)](EfCoreOutboxStore_TDbContext_.RetryFailedAsync.X1OMJECV9MG7HSHD63687CF75.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.RetryFailedAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Sends a failed message again\. It clears the failed time, the attempt count and the time of the next try, so the row is pending again\. It runs at once and does not wait for a `SaveChanges`\. |
| [ToItem\(CatOutboxMessage\)](EfCoreOutboxStore_TDbContext_.ToItem.BXEZCCBN0RWDAXVSNDHFEJ6KB.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.ToItem\(Cat\.Outbox\.EFCore\.CatOutboxMessage\)') | |
| [TryAcquireLeaseAsync\(string, TimeSpan, CancellationToken\)](EfCoreOutboxStore_TDbContext_.TryAcquireLeaseAsync.ZT5MJ6KT8607UXI1NRN935M0D.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>\.TryAcquireLeaseAsync\(string, System\.TimeSpan, System\.Threading\.CancellationToken\)') | Takes or renews the lease of the sender\. Only the holder of the lease sends, so in normal work several instances of a service do not send the same row\. A row can still go twice: after a crash between the send and [MarkSentAsync\(Guid, CancellationToken\)](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.MarkSentAsync.2F803FDL0KU53NXFPHKWHKZT7.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.MarkSentAsync\(System\.Guid,System\.Threading\.CancellationToken\)'), or when one send takes longer than the lease and another instance takes it over\. The receiver handles that, such as with an inbox\. The lease is free when nobody holds it or when it ran out\. |
