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
  
##### >> [Cat\.Messaging Assembly](index.md 'index') >> [Cat\.Messaging Namespace](Cat.Messaging.md 'Cat\.Messaging') >> [CatDirectMessageSender Class](CatDirectMessageSender.md 'Cat\.Messaging\.CatDirectMessageSender')

## CatDirectMessageSender\.SendAsync\(ICatCommandMessage, Nullable\<CatTokenSubject\>, CancellationToken\) Method

Sends a command message to its queue, now\.

```csharp
public System.Threading.Tasks.Task SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage message, System.Nullable<Cat.Messaging.Abstractions.CatTokenSubject> tokenSubject=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Messaging.CatDirectMessageSender.SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage,System.Nullable_Cat.Messaging.Abstractions.CatTokenSubject_,System.Threading.CancellationToken).message'></a>

`message` [ICatCommandMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatCommandMessage.md 'Cat\.Messaging\.Abstractions\.ICatCommandMessage')

The command message to send\.

<a name='Cat.Messaging.CatDirectMessageSender.SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage,System.Nullable_Cat.Messaging.Abstractions.CatTokenSubject_,System.Threading.CancellationToken).tokenSubject'></a>

`tokenSubject` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[CatTokenSubject](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatTokenSubject.md 'Cat\.Messaging\.Abstractions\.CatTokenSubject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Whose token the message carries\. Null sends it without a token and does not ask the [ICatTokenProvider](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatTokenProvider.md 'Cat\.Messaging\.Abstractions\.ICatTokenProvider')\.
[System](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatTokenSubject.md#Cat.Messaging.Abstractions.CatTokenSubject.System 'Cat\.Messaging\.Abstractions\.CatTokenSubject\.System') needs a provider that gives a token for the system, or the call throws\.

<a name='Cat.Messaging.CatDirectMessageSender.SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage,System.Nullable_Cat.Messaging.Abstractions.CatTokenSubject_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [SendAsync\(ICatCommandMessage, Nullable&lt;CatTokenSubject&gt;, CancellationToken\)](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatDirectMessageSender.SendAsync.T7OYX1U0DIRMHQ3EQDW35APR9.md 'Cat\.Messaging\.Abstractions\.ICatDirectMessageSender\.SendAsync\(Cat\.Messaging\.Abstractions\.ICatCommandMessage,System\.Nullable\{Cat\.Messaging\.Abstractions\.CatTokenSubject\},System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that completes when the broker accepted the message\.