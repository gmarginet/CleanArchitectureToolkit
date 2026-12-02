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
  
##### >> [Cat\.Outbox Assembly](index.md 'index') >> [Cat\.Outbox Namespace](Cat.Outbox.md 'Cat\.Outbox')

## OutboxSender Class

Background service that sends the pending messages of the outbox to the transport\.
A message is marked as sent after the transport accepted it, so a crash in between sends it twice, never zero times\.
A receiver must handle a message more than once, and duplicate detection of the bus helps with the same message ID\.
Only the instance that holds the lease of the store sends, so in normal work several instances of a service do not send the same row\.
The sender renews the lease when less than half of [LeaseDuration](CatOutboxOptions.LeaseDuration.md 'Cat\.Outbox\.CatOutboxOptions\.LeaseDuration') is left, so a send starts with at least half of it\.
A send that takes longer than that lets another instance take the lease over, and then a row can go twice too\.

```csharp
internal sealed class OutboxSender : Microsoft.Extensions.Hosting.BackgroundService
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Microsoft\.Extensions\.Hosting\.BackgroundService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.backgroundservice 'Microsoft\.Extensions\.Hosting\.BackgroundService') → OutboxSender

| Constructors | |
| :--- | :--- |
| [OutboxSender\(IServiceScopeFactory, IOptions&lt;CatOutboxOptions&gt;, TimeProvider, ILogger&lt;OutboxSender&gt;\)](OutboxSender..ctor.S0482STW23T0S81E7Z7KTTD43.md 'Cat\.Outbox\.OutboxSender\.OutboxSender\(Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory, Microsoft\.Extensions\.Options\.IOptions\<Cat\.Outbox\.CatOutboxOptions\>, System\.TimeProvider, Microsoft\.Extensions\.Logging\.ILogger\<Cat\.Outbox\.OutboxSender\>\)') | Creates the sender\. |

| Fields | |
| :--- | :--- |
| [\_logger](OutboxSender._logger.md 'Cat\.Outbox\.OutboxSender\.\_logger') | |
| [\_options](OutboxSender._options.md 'Cat\.Outbox\.OutboxSender\.\_options') | |
| [\_retrying](OutboxSender._retrying.md 'Cat\.Outbox\.OutboxSender\.\_retrying') | |
| [\_scopeFactory](OutboxSender._scopeFactory.md 'Cat\.Outbox\.OutboxSender\.\_scopeFactory') | |
| [\_timeProvider](OutboxSender._timeProvider.md 'Cat\.Outbox\.OutboxSender\.\_timeProvider') | |

| Properties | |
| :--- | :--- |
| [Holder](OutboxSender.Holder.md 'Cat\.Outbox\.OutboxSender\.Holder') | The name of this sender in the lease\. It is unique for every instance of the sender\. |

| Methods | |
| :--- | :--- |
| [Describe\(Exception\)](OutboxSender.Describe.WNMA8U4PTLLRM29JWT6NSGXQ4.md 'Cat\.Outbox\.OutboxSender\.Describe\(System\.Exception\)') | |
| [ExecuteAsync\(CancellationToken\)](OutboxSender.ExecuteAsync.W8IYZUY761P4FVJOWAU248NV3.md 'Cat\.Outbox\.OutboxSender\.ExecuteAsync\(System\.Threading\.CancellationToken\)') | |
| [HandleFailureAsync\(ICatOutboxStore, CatOutboxItem, Exception, CatOutboxOptions, CancellationToken\)](OutboxSender.HandleFailureAsync.GM70Y4MH8VCC5LOWUPXX50NT6.md 'Cat\.Outbox\.OutboxSender\.HandleFailureAsync\(Cat\.Outbox\.Abstractions\.ICatOutboxStore, Cat\.Outbox\.Abstractions\.CatOutboxItem, System\.Exception, Cat\.Outbox\.CatOutboxOptions, System\.Threading\.CancellationToken\)') | |
| [IsFinal\(Exception, CatOutboxOptions\)](OutboxSender.IsFinal.0ZIS3IZ63VNDOB73D753LQNJD.md 'Cat\.Outbox\.OutboxSender\.IsFinal\(System\.Exception, Cat\.Outbox\.CatOutboxOptions\)') | |
| [KeyOf\(CatOutboxItem, CatOutboxOrderScope\)](OutboxSender.KeyOf.L0CFW37Z71KQ3WXUQBHJCLMHB.md 'Cat\.Outbox\.OutboxSender\.KeyOf\(Cat\.Outbox\.Abstractions\.CatOutboxItem, Cat\.Outbox\.Abstractions\.CatOutboxOrderScope\)') | |
| [RecordPendingAge\(IReadOnlyList&lt;CatOutboxItem&gt;, CatOutboxOptions\)](OutboxSender.RecordPendingAge.FHUJ9SCMVZH6LQ7LC92U1768A.md 'Cat\.Outbox\.OutboxSender\.RecordPendingAge\(System\.Collections\.Generic\.IReadOnlyList\<Cat\.Outbox\.Abstractions\.CatOutboxItem\>, Cat\.Outbox\.CatOutboxOptions\)') | Updates the gauge `cat.outbox.pending.age` with the oldest row read in this round or still trying\. A row that tries again is forgotten when it was not read well after its next try, such as a row that somebody deleted\. |
| [ReleaseLeaseAsync\(\)](OutboxSender.ReleaseLeaseAsync().md 'Cat\.Outbox\.OutboxSender\.ReleaseLeaseAsync\(\)') | |
| [RetryDelay\(int, CatOutboxOptions\)](OutboxSender.RetryDelay.LWKVFHMBQZ5KNINKXU7SZT4V5.md 'Cat\.Outbox\.OutboxSender\.RetryDelay\(int, Cat\.Outbox\.CatOutboxOptions\)') | Gets the wait before the next try, after the given number of failed tries\. It starts at the poll interval and doubles after every try, up to [MaxRetryDelay](CatOutboxOptions.MaxRetryDelay.md 'Cat\.Outbox\.CatOutboxOptions\.MaxRetryDelay')\. |
| [RunRoundAsync\(CancellationToken\)](OutboxSender.RunRoundAsync.65FS2Y65131AHFKLTY5STMO62.md 'Cat\.Outbox\.OutboxSender\.RunRoundAsync\(System\.Threading\.CancellationToken\)') | Runs one round and says whether the next round starts at once\. It starts at once only after a full batch in which every message was sent, because more messages are likely waiting\. After a failure, or a batch that was not full, the sender waits [PollInterval](CatOutboxOptions.PollInterval.md 'Cat\.Outbox\.CatOutboxOptions\.PollInterval'), so it does not hammer a bus that is down\. A round that ends without an exception updates the gauge `cat.outbox.round.age`\. |
| [SendBatchAsync\(CancellationToken\)](OutboxSender.SendBatchAsync.NMN4VZIULXTCIIEWEMI029RE8.md 'Cat\.Outbox\.OutboxSender\.SendBatchAsync\(System\.Threading\.CancellationToken\)') | Sends one batch\. A failing message holds back the messages with the same key for the rest of the round, and the store holds them back in later rounds until it goes or fails\. The key follows [OrderScope](CatOutboxOptions.OrderScope.md 'Cat\.Outbox\.CatOutboxOptions\.OrderScope')\. The round stops when the sender does not hold the lease, or lost it\. The lease is renewed at the start, and before a message when less than half of [LeaseDuration](CatOutboxOptions.LeaseDuration.md 'Cat\.Outbox\.CatOutboxOptions\.LeaseDuration') is left\. |
| [SendPendingAsync\(CancellationToken\)](OutboxSender.SendPendingAsync.TR1Z0LR1H15UXL56SVC5WUGY1.md 'Cat\.Outbox\.OutboxSender\.SendPendingAsync\(System\.Threading\.CancellationToken\)') | Sends one batch, see [SendBatchAsync\(CancellationToken\)](OutboxSender.SendBatchAsync.NMN4VZIULXTCIIEWEMI029RE8.md 'Cat\.Outbox\.OutboxSender\.SendBatchAsync\(System\.Threading\.CancellationToken\)')\. |
