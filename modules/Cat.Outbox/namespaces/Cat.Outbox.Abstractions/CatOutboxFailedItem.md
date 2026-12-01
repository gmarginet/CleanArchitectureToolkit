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

## CatOutboxFailedItem Class

A message that the sender gave up on\. It stays in the outbox until you send it again or delete it\.

```csharp
public class CatOutboxFailedItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutboxFailedItem

| Fields | |
| :--- | :--- |
| [LastErrorMaxLength](CatOutboxFailedItem.LastErrorMaxLength.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.LastErrorMaxLength') | The longest [LastError](CatOutboxFailedItem.LastError.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.LastError') that a store keeps\. A longer error is cut\. |

| Properties | |
| :--- | :--- |
| [AttemptCount](CatOutboxFailedItem.AttemptCount.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.AttemptCount') | How many times the sender tried\. |
| [CreatedAt](CatOutboxFailedItem.CreatedAt.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.CreatedAt') | When the message was stored\. |
| [EntityName](CatOutboxFailedItem.EntityName.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.EntityName') | The queue or topic name\. |
| [FailedAt](CatOutboxFailedItem.FailedAt.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.FailedAt') | When the sender gave up on the message\. |
| [Id](CatOutboxFailedItem.Id.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.Id') | The ID of the outbox row\. Pass it to [RetryFailedAsync\(Guid, CancellationToken\)](ICatOutboxStore.RetryFailedAsync.U5MMJBVX5WXRL09KVUMDMNPK2.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.RetryFailedAsync\(System\.Guid, System\.Threading\.CancellationToken\)') to send the message again\. |
| [LastError](CatOutboxFailedItem.LastError.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.LastError') | The type and the message of the last error, at most [LastErrorMaxLength](CatOutboxFailedItem.LastErrorMaxLength.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.LastErrorMaxLength') characters\. The stack trace is in the log\. |
| [MessageId](CatOutboxFailedItem.MessageId.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.MessageId') | The ID of the message\. |
| [SessionId](CatOutboxFailedItem.SessionId.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.SessionId') | The session of the message, if it has one\. |
| [Subject](CatOutboxFailedItem.Subject.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.Subject') | The subject of the message\. |
