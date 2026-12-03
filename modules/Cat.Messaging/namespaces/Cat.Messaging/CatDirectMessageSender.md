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
  
##### >> [Cat\.Messaging Assembly](index.md 'index') >> [Cat\.Messaging Namespace](Cat.Messaging.md 'Cat\.Messaging')

## CatDirectMessageSender Class

Default [ICatDirectMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatDirectMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatDirectMessageSender')\. Builds the message like the other senders and gives it to the transport, never to the outbox\.

```csharp
internal sealed class CatDirectMessageSender : Cat.Messaging.Abstractions.ICatDirectMessageSender
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatDirectMessageSender

Implements [ICatDirectMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatDirectMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatDirectMessageSender')

| Constructors | |
| :--- | :--- |
| [CatDirectMessageSender\(ICatMessageNameResolver, ICatMessageSerializer, ICatMessageTransport, ICatTokenProvider\)](CatDirectMessageSender..ctor.3NKO7BGKCETVV6BJXJMX42707.md 'Cat\.Messaging\.CatDirectMessageSender\.CatDirectMessageSender\(Cat\.Messaging\.Abstractions\.ICatMessageNameResolver, Cat\.Messaging\.ICatMessageSerializer, Cat\.Messaging\.Abstractions\.ICatMessageTransport, Cat\.Messaging\.Abstractions\.ICatTokenProvider\)') | Creates the sender\. |

| Fields | |
| :--- | :--- |
| [\_nameResolver](CatDirectMessageSender._nameResolver.md 'Cat\.Messaging\.CatDirectMessageSender\.\_nameResolver') | |
| [\_serializer](CatDirectMessageSender._serializer.md 'Cat\.Messaging\.CatDirectMessageSender\.\_serializer') | |
| [\_tokenProvider](CatDirectMessageSender._tokenProvider.md 'Cat\.Messaging\.CatDirectMessageSender\.\_tokenProvider') | |
| [\_transport](CatDirectMessageSender._transport.md 'Cat\.Messaging\.CatDirectMessageSender\.\_transport') | |

| Methods | |
| :--- | :--- |
| [PublishAsync\(ICatEventMessage, Nullable&lt;CatTokenSubject&gt;, CancellationToken\)](CatDirectMessageSender.PublishAsync.523EA1NN9LCSP9OEGLLWD8636.md 'Cat\.Messaging\.CatDirectMessageSender\.PublishAsync\(Cat\.Messaging\.Abstractions\.ICatEventMessage, System\.Nullable\<Cat\.Messaging\.Abstractions\.CatTokenSubject\>, System\.Threading\.CancellationToken\)') | Publishes an event to its topic, now\. |
| [SendAsync\(ICatCommandMessage, Nullable&lt;CatTokenSubject&gt;, CancellationToken\)](CatDirectMessageSender.SendAsync.JOJ7CP29CI47Z4RYHK4EFVY1.md 'Cat\.Messaging\.CatDirectMessageSender\.SendAsync\(Cat\.Messaging\.Abstractions\.ICatCommandMessage, System\.Nullable\<Cat\.Messaging\.Abstractions\.CatTokenSubject\>, System\.Threading\.CancellationToken\)') | Sends a command message to its queue, now\. |
| [SendNowAsync\(ICatMessage, CatMessageKind, Nullable&lt;CatTokenSubject&gt;, CancellationToken\)](CatDirectMessageSender.SendNowAsync.1ZMZ3XR5N5OAXPARVD00YHNKE.md 'Cat\.Messaging\.CatDirectMessageSender\.SendNowAsync\(Cat\.Messaging\.Abstractions\.ICatMessage, Cat\.Messaging\.Abstractions\.CatMessageKind, System\.Nullable\<Cat\.Messaging\.Abstractions\.CatTokenSubject\>, System\.Threading\.CancellationToken\)') | |
