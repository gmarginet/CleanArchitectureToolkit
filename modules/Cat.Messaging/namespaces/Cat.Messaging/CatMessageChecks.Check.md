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
  
##### >> [Cat\.Messaging Assembly](index.md 'index') >> [Cat\.Messaging Namespace](Cat.Messaging.md 'Cat\.Messaging') >> [CatMessageChecks Class](CatMessageChecks.md 'Cat\.Messaging\.CatMessageChecks')

## CatMessageChecks\.Check Method

| Overloads | |
| :--- | :--- |
| [Check\(ICatMessage\)](CatMessageChecks.Check.md#Cat.Messaging.CatMessageChecks.Check(Cat.Messaging.Abstractions.ICatMessage) 'Cat\.Messaging\.CatMessageChecks\.Check\(Cat\.Messaging\.Abstractions\.ICatMessage\)') | Checks a message\. Whether it needs a session comes from [RequiresSession](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatMessageAttribute.RequiresSession.md 'Cat\.Messaging\.Abstractions\.CatMessageAttribute\.RequiresSession') of its type\. |
| [Check\(ICatMessage, bool\)](CatMessageChecks.Check.md#Cat.Messaging.CatMessageChecks.Check(Cat.Messaging.Abstractions.ICatMessage,bool) 'Cat\.Messaging\.CatMessageChecks\.Check\(Cat\.Messaging\.Abstractions\.ICatMessage, bool\)') | Checks a message, when the caller already knows whether its queue needs sessions, such as from an [ICatMessageNameResolver](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageNameResolver.md 'Cat\.Messaging\.Abstractions\.ICatMessageNameResolver')\. |

<a name='Cat.Messaging.CatMessageChecks.Check(Cat.Messaging.Abstractions.ICatMessage)'></a>

## CatMessageChecks\.Check\(ICatMessage\) Method

Checks a message\. Whether it needs a session comes from [RequiresSession](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatMessageAttribute.RequiresSession.md 'Cat\.Messaging\.Abstractions\.CatMessageAttribute\.RequiresSession') of its type\.

```csharp
public static void Check(Cat.Messaging.Abstractions.ICatMessage message);
```
#### Parameters

<a name='Cat.Messaging.CatMessageChecks.Check(Cat.Messaging.Abstractions.ICatMessage).message'></a>

`message` [ICatMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessage.md 'Cat\.Messaging\.Abstractions\.ICatMessage')

The message to check\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
The message is null\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The message is a value type, is both an event and a command message or neither,
            has an empty [MessageId](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessage.MessageId.md 'Cat\.Messaging\.Abstractions\.ICatMessage\.MessageId'), or needs a session and has no [SessionId](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatSessionMessage.SessionId.md 'Cat\.Messaging\.Abstractions\.ICatSessionMessage\.SessionId')\.

<a name='Cat.Messaging.CatMessageChecks.Check(Cat.Messaging.Abstractions.ICatMessage,bool)'></a>

## CatMessageChecks\.Check\(ICatMessage, bool\) Method

Checks a message, when the caller already knows whether its queue needs sessions, such as from an [ICatMessageNameResolver](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageNameResolver.md 'Cat\.Messaging\.Abstractions\.ICatMessageNameResolver')\.

```csharp
public static void Check(Cat.Messaging.Abstractions.ICatMessage message, bool requiresSession);
```
#### Parameters

<a name='Cat.Messaging.CatMessageChecks.Check(Cat.Messaging.Abstractions.ICatMessage,bool).message'></a>

`message` [ICatMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessage.md 'Cat\.Messaging\.Abstractions\.ICatMessage')

The message to check\.

<a name='Cat.Messaging.CatMessageChecks.Check(Cat.Messaging.Abstractions.ICatMessage,bool).requiresSession'></a>

`requiresSession` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the queue of the message needs sessions\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
The message is null\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The message is a value type, is both an event and a command message or neither,
            has an empty [MessageId](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessage.MessageId.md 'Cat\.Messaging\.Abstractions\.ICatMessage\.MessageId'), or needs a session and has no [SessionId](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatSessionMessage.SessionId.md 'Cat\.Messaging\.Abstractions\.ICatSessionMessage\.SessionId')\.