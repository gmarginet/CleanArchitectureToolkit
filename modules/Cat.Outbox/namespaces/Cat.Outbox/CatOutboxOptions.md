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

## CatOutboxOptions Class

Settings of the outbox sender\.

```csharp
public class CatOutboxOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutboxOptions

| Properties | |
| :--- | :--- |
| [BatchSize](CatOutboxOptions.BatchSize.md 'Cat\.Outbox\.CatOutboxOptions\.BatchSize') | The maximum number of messages the sender takes in one round\. The default is 50\. |
| [IsFinalError](CatOutboxOptions.IsFinalError.md 'Cat\.Outbox\.CatOutboxOptions\.IsFinalError') | Says whether an error of the transport is final, so another try cannot help, such as a message that is too large for the bus\. When it returns true, the sender marks the row as failed at once, as after the last try, and the row no longer holds back its key\. The default is null: every error gets all its tries\. When the function throws, the sender logs a warning and treats the error as one that can pass\. |
| [LeaseDuration](CatOutboxOptions.LeaseDuration.md 'Cat\.Outbox\.CatOutboxOptions\.LeaseDuration') | How long the lease of the sender lasts\. Only the instance that holds the lease sends\. It renews the lease at the start of a round, and before a message when less than half of the lease is left, so a send always starts with at least half of the lease left\. When that instance stops without giving the lease back, another instance takes over after this time\. The default is 2 minutes\. Keep half of it longer than one send can take, retries of the transport included\. |
| [MaxAttempts](CatOutboxOptions.MaxAttempts.md 'Cat\.Outbox\.CatOutboxOptions\.MaxAttempts') | How many tries a message gets before the sender marks it as failed and stops trying\. The default is 15\. With the default waits, a message is marked as failed after about 45 minutes\. Null means never give up: the message keeps trying and holds back its key until it goes\. Choose null when a receiver breaks if one message is skipped, such as a projection that needs every event in order\. |
| [MaxRetryDelay](CatOutboxOptions.MaxRetryDelay.md 'Cat\.Outbox\.CatOutboxOptions\.MaxRetryDelay') | The longest wait between two tries of a failing message\. The wait starts at [PollInterval](CatOutboxOptions.PollInterval.md 'Cat\.Outbox\.CatOutboxOptions\.PollInterval') and doubles after every failed try, until it reaches this value\. The default is 5 minutes\. |
| [OrderScope](CatOutboxOptions.OrderScope.md 'Cat\.Outbox\.CatOutboxOptions\.OrderScope') | Which messages a failing message holds back\. The default is [PerEntitySession](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxOrderScope.md#Cat.Outbox.Abstractions.CatOutboxOrderScope.PerEntitySession 'Cat\.Outbox\.Abstractions\.CatOutboxOrderScope\.PerEntitySession'): a broken queue or topic only holds back its own messages\. |
| [PollInterval](CatOutboxOptions.PollInterval.md 'Cat\.Outbox\.CatOutboxOptions\.PollInterval') | How long the sender waits before it looks for pending messages again\. The default is 5 seconds\. It is also the first wait after a failed try\. |
