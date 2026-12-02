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
  
##### >> [Cat\.Outbox\.Abstractions Assembly](index.md 'index') >> [Cat\.Outbox\.Abstractions Namespace](Cat.Outbox.Abstractions.md 'Cat\.Outbox\.Abstractions')

## ICatOutboxStore Interface

Stores the messages of the outbox\. `Cat.Outbox.EFCore` has the implementation for EF Core\.
A row is pending, sent or failed\. A pending row has no sent time and no failed time\.

```csharp
public interface ICatOutboxStore
```

| Methods | |
| :--- | :--- |
| [AddAsync\(CatOutgoingMessage, CancellationToken\)](ICatOutboxStore.AddAsync.57PSOWRE56DIX02KNN37FCH98.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.AddAsync\(Cat\.Messaging\.Abstractions\.CatOutgoingMessage, System\.Threading\.CancellationToken\)') | Adds a message to the outbox\. It does not save by itself\. The unit of work that saves the data saves the message too, which is the whole point of the outbox\. |
| [DeleteFailedOlderThanAsync\(DateTimeOffset, CancellationToken\)](ICatOutboxStore.DeleteFailedOlderThanAsync.OYUE5166QROWXUNNPFNHGY0U2.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.DeleteFailedOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the rows that failed before the given time\. Nothing else deletes a failed row\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job, after the time you give your support team to look at a failed message\. A failed row holds the body and the properties of the message, so this is also how you stop keeping them\. |
| [DeleteOlderThanAsync\(DateTimeOffset, CancellationToken\)](ICatOutboxStore.DeleteOlderThanAsync.08TV8F6OJVWJDB71AKLD87UO6.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.DeleteOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the rows that were sent before the given time\. A row that is pending or failed is never deleted\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\. Keep a sent row for a while, so you can still look up a message that went missing\. |
| [GetFailedAsync\(int, int, CancellationToken\)](ICatOutboxStore.GetFailedAsync.CIRZJPX3X0VAO68UZ471CAJO4.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.GetFailedAsync\(int, int, System\.Threading\.CancellationToken\)') | Gets the failed messages, the oldest failure first\. Use it for an admin endpoint or a support screen\. Rows with the same failed time come in the order of their ID, so the pages do not overlap\. |
| [GetPendingAsync\(int, CatOutboxOrderScope, DateTimeOffset, CancellationToken\)](ICatOutboxStore.GetPendingAsync.1MV6720D25OLDI3X0FY0O68O3.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Gets the pending messages that may be sent now, oldest first\. It leaves out a row whose next try is later than [now](ICatOutboxStore.GetPendingAsync.1MV6720D25OLDI3X0FY0O68O3.md#Cat.Outbox.Abstractions.ICatOutboxStore.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).now 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)\.now')\. It also leaves out a row when an older pending row of the same key failed at least once, so the order of the key is kept\. The key depends on [orderScope](ICatOutboxStore.GetPendingAsync.1MV6720D25OLDI3X0FY0O68O3.md#Cat.Outbox.Abstractions.ICatOutboxStore.GetPendingAsync(int,Cat.Outbox.Abstractions.CatOutboxOrderScope,System.DateTimeOffset,System.Threading.CancellationToken).orderScope 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.GetPendingAsync\(int, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope, System\.DateTimeOffset, System\.Threading\.CancellationToken\)\.orderScope'): the entity and the session, the whole outbox, or no key at all\. A row that cannot be turned into a message comes back with its [ReadError](CatOutboxItem.ReadError.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.ReadError') set, and the store does not throw\. |
| [GetRetryingAsync\(int, int, CancellationToken\)](ICatOutboxStore.GetRetryingAsync.3EHRAFRG1Q9LZCDJ7W0QKLEYA.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.GetRetryingAsync\(int, int, System\.Threading\.CancellationToken\)') | Gets the pending messages that failed at least once and that the sender still tries, the oldest first\. A blocked key shows up here, also when `MaxAttempts` is null and the row never fails for good\. Rows with the same stored time come in the order of their ID, so the pages do not overlap\. |
| [MarkFailedAsync\(Guid, string, DateTimeOffset, CancellationToken\)](ICatOutboxStore.MarkFailedAsync.JBQW301SOQKL0WQEFI1MCZ8KA.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.MarkFailedAsync\(System\.Guid, string, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Marks a message as failed, so the sender stops trying it\. It adds one to the attempt count and keeps the error\. The row stops holding back the rows behind it\. It saves at once\. |
| [MarkSentAsync\(Guid, CancellationToken\)](ICatOutboxStore.MarkSentAsync.2F803FDL0KU53NXFPHKWHKZT7.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.MarkSentAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Marks a message as sent and saves that\. |
| [RecordFailedAttemptAsync\(Guid, string, DateTimeOffset, CancellationToken\)](ICatOutboxStore.RecordFailedAttemptAsync.4FDPES9TYPU83KYVB9I6CZHT1.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.RecordFailedAttemptAsync\(System\.Guid, string, System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Records a failed try that is tried again later\. It adds one to the attempt count, keeps the error and sets the time of the next try\. It saves at once\. |
| [ReleaseLeaseAsync\(string, CancellationToken\)](ICatOutboxStore.ReleaseLeaseAsync.AH7SZ698CEV66OJV7HG9FEJQC.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.ReleaseLeaseAsync\(string, System\.Threading\.CancellationToken\)') | Gives the lease back when the sender stops, so another instance can take over at once\. It does nothing when another sender holds it\. |
| [RetryAllFailedAsync\(CancellationToken\)](ICatOutboxStore.RetryAllFailedAsync.I16BTMU0PYVPYA854QMEV5FU3.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.RetryAllFailedAsync\(System\.Threading\.CancellationToken\)') | Sends every failed message again, for example after a long outage of the bus\. It works like [RetryFailedAsync\(Guid, CancellationToken\)](ICatOutboxStore.RetryFailedAsync.U5MMJBVX5WXRL09KVUMDMNPK2.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.RetryFailedAsync\(System\.Guid, System\.Threading\.CancellationToken\)') for each row\. |
| [RetryFailedAsync\(Guid, CancellationToken\)](ICatOutboxStore.RetryFailedAsync.U5MMJBVX5WXRL09KVUMDMNPK2.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.RetryFailedAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Sends a failed message again\. It clears the failed time, the attempt count and the time of the next try, so the row is pending again\. It runs at once and does not wait for a `SaveChanges`\. |
| [TryAcquireLeaseAsync\(string, TimeSpan, CancellationToken\)](ICatOutboxStore.TryAcquireLeaseAsync.CT717QEJAWXBCT5U7LBT8K477.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.TryAcquireLeaseAsync\(string, System\.TimeSpan, System\.Threading\.CancellationToken\)') | Takes or renews the lease of the sender\. Only the holder of the lease sends, so in normal work several instances of a service do not send the same row\. A row can still go twice: after a crash between the send and [MarkSentAsync\(Guid, CancellationToken\)](ICatOutboxStore.MarkSentAsync.2F803FDL0KU53NXFPHKWHKZT7.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.MarkSentAsync\(System\.Guid, System\.Threading\.CancellationToken\)'), or when one send takes longer than the lease and another instance takes it over\. The receiver handles that, such as with an inbox\. The lease is free when nobody holds it or when it ran out\. |
