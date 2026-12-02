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

## CatOutboxItem Class

A message that waits in the outbox to be sent\.

```csharp
public class CatOutboxItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutboxItem

| Properties | |
| :--- | :--- |
| [AttemptCount](CatOutboxItem.AttemptCount.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.AttemptCount') | How many times the sender tried to send the message and failed\. |
| [CreatedAt](CatOutboxItem.CreatedAt.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.CreatedAt') | When the message was stored\. The sender uses it for the gauge `cat.outbox.pending.age`\. A store fills it\. The sender leaves an item with the default value out of the gauge\. |
| [Id](CatOutboxItem.Id.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.Id') | The ID of the outbox row\. The store uses it to mark the row as sent or failed\. |
| [Message](CatOutboxItem.Message.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.Message') | The stored message\. It can be incomplete when [ReadError](CatOutboxItem.ReadError.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.ReadError') is set, so the sender only uses it for the log\. |
| [ReadError](CatOutboxItem.ReadError.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.ReadError') | Why the store could not turn the row into a message, such as broken JSON in the properties\. Null when the row was read\. The sender marks such a row as failed at once, because trying again cannot fix it\. A store fills it instead of throwing, so one broken row does not stop the whole batch\. |
