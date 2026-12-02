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

## CatOutboxRetryingItem Class

A pending message that failed at least once and that the sender still tries\.
While it waits, it holds back the messages behind it with the same key\.

```csharp
public class CatOutboxRetryingItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutboxRetryingItem

| Properties | |
| :--- | :--- |
| [AttemptCount](CatOutboxRetryingItem.AttemptCount.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.AttemptCount') | How many times the sender tried and failed\. |
| [CreatedAt](CatOutboxRetryingItem.CreatedAt.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.CreatedAt') | When the message was stored\. |
| [EntityName](CatOutboxRetryingItem.EntityName.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.EntityName') | The queue or topic name\. |
| [Id](CatOutboxRetryingItem.Id.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.Id') | The ID of the outbox row\. |
| [LastError](CatOutboxRetryingItem.LastError.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.LastError') | The type and the message of the last error, at most [LastErrorMaxLength](CatOutboxFailedItem.LastErrorMaxLength.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.LastErrorMaxLength') characters\. The stack trace is in the log\. |
| [MessageId](CatOutboxRetryingItem.MessageId.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.MessageId') | The ID of the message\. |
| [NextAttemptAt](CatOutboxRetryingItem.NextAttemptAt.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.NextAttemptAt') | The earliest time of the next try\. |
| [SessionId](CatOutboxRetryingItem.SessionId.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.SessionId') | The session of the message, if it has one\. |
| [Subject](CatOutboxRetryingItem.Subject.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem\.Subject') | The subject of the message\. |
