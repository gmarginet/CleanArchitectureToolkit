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
  
##### >> [Cat\.Messaging Assembly](index.md 'index')

## Cat\.Messaging Namespace

Provides the default [ICatMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatMessageSender')\.
It applies the name convention, serializes the message with System\.Text\.Json and hands it to the transport or the outbox\.

| Classes | |
| :--- | :--- |
| [CatDirectMessageSender](CatDirectMessageSender.md 'Cat\.Messaging\.CatDirectMessageSender') | Default [ICatDirectMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatDirectMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatDirectMessageSender')\. Builds the message like the other senders and gives it to the transport, never to the outbox\. |
| [CatMessageChecks](CatMessageChecks.md 'Cat\.Messaging\.CatMessageChecks') | The checks that a message passes before the sender accepts it, so a mistake fails in the code that sends it and not later at the bus\. The senders of the module call it, and so does the fake sender of `Cat.UnitTesting.Messaging`, so a unit test fails for the same reasons as production\. |
| [CatMessageNameResolver](CatMessageNameResolver.md 'Cat\.Messaging\.CatMessageNameResolver') | Default [ICatMessageNameResolver](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageNameResolver.md 'Cat\.Messaging\.Abstractions\.ICatMessageNameResolver')\. The full name of the type, with its namespace, is the name on the bus, unless [CatMessageAttribute](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatMessageAttribute.md 'Cat\.Messaging\.Abstractions\.CatMessageAttribute') says otherwise\. So two services that both declare `StatusChanged` get two queues or topics\. |
| [CatMessageSender](CatMessageSender.md 'Cat\.Messaging\.CatMessageSender') | |
| [CatMessageSenderBase](CatMessageSenderBase.md 'Cat\.Messaging\.CatMessageSenderBase') | The shared work of [ICatMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatMessageSender') and [ICatSystemMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatSystemMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatSystemMessageSender')\. They differ only in the subject of the token\. Builds a [CatOutgoingMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatOutgoingMessage.md 'Cat\.Messaging\.Abstractions\.CatOutgoingMessage') from the message and gives it to the [ICatOutgoingMessageSink](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatOutgoingMessageSink.md 'Cat\.Messaging\.Abstractions\.ICatOutgoingMessageSink')\. |
| [CatOutgoingMessageFactory](CatOutgoingMessageFactory.md 'Cat\.Messaging\.CatOutgoingMessageFactory') | Builds the [CatOutgoingMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatOutgoingMessage.md 'Cat\.Messaging\.Abstractions\.CatOutgoingMessage') of a message, without the token\. Every sender uses it, so they all write the same message\. |
| [CatSystemMessageSender](CatSystemMessageSender.md 'Cat\.Messaging\.CatSystemMessageSender') | |
| [DirectMessageSink](DirectMessageSink.md 'Cat\.Messaging\.DirectMessageSink') | Default [ICatOutgoingMessageSink](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatOutgoingMessageSink.md 'Cat\.Messaging\.Abstractions\.ICatOutgoingMessageSink')\. Sends the message to the transport at once, with no outbox\. |
| [SystemTextJsonMessageSerializer](SystemTextJsonMessageSerializer.md 'Cat\.Messaging\.SystemTextJsonMessageSerializer') | [ICatMessageSerializer](ICatMessageSerializer.md 'Cat\.Messaging\.ICatMessageSerializer') on System\.Text\.Json with the web defaults\. |

| Interfaces | |
| :--- | :--- |
| [ICatMessageSerializer](ICatMessageSerializer.md 'Cat\.Messaging\.ICatMessageSerializer') | The small internal seam around the serializer\. Only System\.Text\.Json sits behind it for now\. |
