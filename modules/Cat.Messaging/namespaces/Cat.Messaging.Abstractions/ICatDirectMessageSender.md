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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.MESSAGING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Messaging\.Abstractions Assembly](index.md 'index') >> [Cat\.Messaging\.Abstractions Namespace](Cat.Messaging.Abstractions.md 'Cat\.Messaging\.Abstractions')

## ICatDirectMessageSender Interface

Sends a message straight to the [ICatMessageTransport](ICatMessageTransport.md 'Cat\.Messaging\.Abstractions\.ICatMessageTransport')\. It never goes through the [ICatOutgoingMessageSink](ICatOutgoingMessageSink.md 'Cat\.Messaging\.Abstractions\.ICatOutgoingMessageSink'),
so the outbox never stores it, also when the outbox is on\.

```csharp
public interface ICatDirectMessageSender
```

### Remarks
Use it only for work that has its own way to repeat a failed send, such as a reader with a saved position\.
The message is sent when the call returns, or the call throws\. Nothing saves it for later\.
A handler that changes data uses [ICatMessageSender](ICatMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatMessageSender'), so the message is stored together with the change when the outbox is on\.

| Methods | |
| :--- | :--- |
| [PublishAsync\(ICatEventMessage, Nullable&lt;CatTokenSubject&gt;, CancellationToken\)](ICatDirectMessageSender.PublishAsync.BTA0KW1YKQPVH4LEDKLBZ1FR9.md 'Cat\.Messaging\.Abstractions\.ICatDirectMessageSender\.PublishAsync\(Cat\.Messaging\.Abstractions\.ICatEventMessage, System\.Nullable\<Cat\.Messaging\.Abstractions\.CatTokenSubject\>, System\.Threading\.CancellationToken\)') | Publishes an event to its topic, now\. |
| [SendAsync\(ICatCommandMessage, Nullable&lt;CatTokenSubject&gt;, CancellationToken\)](ICatDirectMessageSender.SendAsync.T7OYX1U0DIRMHQ3EQDW35APR9.md 'Cat\.Messaging\.Abstractions\.ICatDirectMessageSender\.SendAsync\(Cat\.Messaging\.Abstractions\.ICatCommandMessage, System\.Nullable\<Cat\.Messaging\.Abstractions\.CatTokenSubject\>, System\.Threading\.CancellationToken\)') | Sends a command message to its queue, now\. |
