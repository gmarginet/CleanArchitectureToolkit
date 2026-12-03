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
  
##### >> [Cat\.Messaging Assembly](index.md 'index') >> [Cat\.Messaging Namespace](Cat.Messaging.md 'Cat\.Messaging') >> [CatOutgoingMessageFactory Class](CatOutgoingMessageFactory.md 'Cat\.Messaging\.CatOutgoingMessageFactory')

## CatOutgoingMessageFactory\.Create\(ICatMessage, CatMessageKind, Nullable\<DateTimeOffset\>, ICatMessageNameResolver, ICatMessageSerializer\) Method

Checks the message and builds what goes to the bus: the name, the body, the ids and both cultures of the sender\.

```csharp
public static Cat.Messaging.Abstractions.CatOutgoingMessage Create(Cat.Messaging.Abstractions.ICatMessage message, Cat.Messaging.Abstractions.CatMessageKind kind, System.Nullable<System.DateTimeOffset> scheduledAt, Cat.Messaging.Abstractions.ICatMessageNameResolver nameResolver, Cat.Messaging.ICatMessageSerializer serializer);
```
#### Parameters

<a name='Cat.Messaging.CatOutgoingMessageFactory.Create(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_System.DateTimeOffset_,Cat.Messaging.Abstractions.ICatMessageNameResolver,Cat.Messaging.ICatMessageSerializer).message'></a>

`message` [ICatMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessage.md 'Cat\.Messaging\.Abstractions\.ICatMessage')

The message to send\.

<a name='Cat.Messaging.CatOutgoingMessageFactory.Create(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_System.DateTimeOffset_,Cat.Messaging.Abstractions.ICatMessageNameResolver,Cat.Messaging.ICatMessageSerializer).kind'></a>

`kind` [CatMessageKind](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatMessageKind.md 'Cat\.Messaging\.Abstractions\.CatMessageKind')

Event or command\.

<a name='Cat.Messaging.CatOutgoingMessageFactory.Create(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_System.DateTimeOffset_,Cat.Messaging.Abstractions.ICatMessageNameResolver,Cat.Messaging.ICatMessageSerializer).scheduledAt'></a>

`scheduledAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment the bus must deliver the message, or null for now\.

<a name='Cat.Messaging.CatOutgoingMessageFactory.Create(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_System.DateTimeOffset_,Cat.Messaging.Abstractions.ICatMessageNameResolver,Cat.Messaging.ICatMessageSerializer).nameResolver'></a>

`nameResolver` [ICatMessageNameResolver](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageNameResolver.md 'Cat\.Messaging\.Abstractions\.ICatMessageNameResolver')

Finds the queue or topic name of the message type\.

<a name='Cat.Messaging.CatOutgoingMessageFactory.Create(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_System.DateTimeOffset_,Cat.Messaging.Abstractions.ICatMessageNameResolver,Cat.Messaging.ICatMessageSerializer).serializer'></a>

`serializer` [ICatMessageSerializer](ICatMessageSerializer.md 'Cat\.Messaging\.ICatMessageSerializer')

Turns the message into a body\.

#### Returns
[CatOutgoingMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatOutgoingMessage.md 'Cat\.Messaging\.Abstractions\.CatOutgoingMessage')  
The message, ready for a token\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
The message is null\.