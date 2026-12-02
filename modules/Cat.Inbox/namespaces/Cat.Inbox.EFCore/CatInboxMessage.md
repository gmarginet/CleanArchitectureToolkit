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

## CatInboxMessage Class

One row of the inbox table: a message that the service handled, or that a copy claimed and is handling right now\.

```csharp
public class CatInboxMessage
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatInboxMessage

| Fields | |
| :--- | :--- |
| [ClaimedByMaxLength](CatInboxMessage.ClaimedByMaxLength.md 'Cat\.Inbox\.EFCore\.CatInboxMessage\.ClaimedByMaxLength') | The most characters of [ClaimedBy](CatInboxMessage.ClaimedBy.md 'Cat\.Inbox\.EFCore\.CatInboxMessage\.ClaimedBy')\. |

| Properties | |
| :--- | :--- |
| [ClaimedBy](CatInboxMessage.ClaimedBy.md 'Cat\.Inbox\.EFCore\.CatInboxMessage\.ClaimedBy') | The token of the copy that claimed the row\. Null for a row that was added without a claim\. A release and a mark only touch a row that still carries their own token\. |
| [ClaimExpiresAt](CatInboxMessage.ClaimExpiresAt.md 'Cat\.Inbox\.EFCore\.CatInboxMessage\.ClaimExpiresAt') | When the claim runs out\. Null when the message is handled\. A released claim holds a fixed time long gone, and a claim that never runs out by time holds the last day of the year 9999\. |
| [HandledAt](CatInboxMessage.HandledAt.md 'Cat\.Inbox\.EFCore\.CatInboxMessage\.HandledAt') | When the message was handled\. While the row is claimed, it is the time of the claim\. The cleanup deletes the rows by this time\. |
| [MessageId](CatInboxMessage.MessageId.md 'Cat\.Inbox\.EFCore\.CatInboxMessage\.MessageId') | The ID of the message, as the sender set it\. It is the key of the table, so a second row for the same message fails\. |
| [MessageType](CatInboxMessage.MessageType.md 'Cat\.Inbox\.EFCore\.CatInboxMessage\.MessageType') | The name of the message type\. |
