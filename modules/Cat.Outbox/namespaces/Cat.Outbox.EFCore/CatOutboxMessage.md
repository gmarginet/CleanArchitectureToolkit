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

## CatOutboxMessage Class

One row of the outbox table\.

```csharp
public class CatOutboxMessage
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutboxMessage

| Fields | |
| :--- | :--- |
| [TraceParentMaxLength](CatOutboxMessage.TraceParentMaxLength.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.TraceParentMaxLength') | The length of a W3C `traceparent`, which is the format that the outbox saves\. |

| Properties | |
| :--- | :--- |
| [AttemptCount](CatOutboxMessage.AttemptCount.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.AttemptCount') | How many times the sender tried and failed\. It starts at 0\. |
| [Body](CatOutboxMessage.Body.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.Body') | The serialized message\. |
| [ContentType](CatOutboxMessage.ContentType.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.ContentType') | The content type of the body\. |
| [CorrelationId](CatOutboxMessage.CorrelationId.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.CorrelationId') | The ID of the business flow\. |
| [CreatedAt](CatOutboxMessage.CreatedAt.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.CreatedAt') | When the row was added\. |
| [EntityName](CatOutboxMessage.EntityName.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.EntityName') | The queue or topic name\. |
| [FailedAt](CatOutboxMessage.FailedAt.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.FailedAt') | When the sender gave up on the message\. Null while it is pending or sent\. A failed row holds back no other row\. |
| [Id](CatOutboxMessage.Id.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.Id') | The ID of the row\. |
| [Kind](CatOutboxMessage.Kind.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.Kind') | Whether the message is a command message \(queue\) or an event \(topic\)\. |
| [LastError](CatOutboxMessage.LastError.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.LastError') | The type and the message of the last error, at most 2000 characters\. Null when the message never failed\. |
| [MessageId](CatOutboxMessage.MessageId.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.MessageId') | The ID of the message\. |
| [NextAttemptAt](CatOutboxMessage.NextAttemptAt.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.NextAttemptAt') | The earliest time of the next try after a failed try\. Null when the message never failed\. |
| [PropertiesJson](CatOutboxMessage.PropertiesJson.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.PropertiesJson') | The extra properties of the message, as JSON\. Null when there are none\. |
| [ScheduledAt](CatOutboxMessage.ScheduledAt.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.ScheduledAt') | The moment the bus must deliver the message, if it is scheduled\. |
| [SentAt](CatOutboxMessage.SentAt.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.SentAt') | When the message was sent to the transport\. Null while it is pending or failed\. |
| [SessionId](CatOutboxMessage.SessionId.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.SessionId') | The session of the message, if it has one\. |
| [Subject](CatOutboxMessage.Subject.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.Subject') | The subject of the message\. |
| [TraceParent](CatOutboxMessage.TraceParent.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.TraceParent') | The W3C `traceparent` of the activity that was running when the message was stored\. The sender puts it on the message as its `Diagnostic-Id`, so the receiver continues the trace of the caller\. Null when no activity ran\. |
