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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.EVENTPROCESSOR](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index') >> [Cat\.EventProcessor Namespace](Cat.EventProcessor.md 'Cat\.EventProcessor') >> [CatMessageReceiver Class](CatMessageReceiver.md 'Cat\.EventProcessor\.CatMessageReceiver')

## CatMessageReceiver\.ClaimAsync\(ICatHandledMessages, string, CatReceiveRegistration, CatIncomingMessage, InboxOutcome, CancellationToken\) Method

Claims the message in the inbox before the handler, and marks the claim as handled so the first save of the work commits the mark\.
A redelivery, with a delivery count of 2 or more, comes after a crash or a lock that ran out, so it takes over the claim of the first delivery\.
A first delivery that finds a running claim is a duplicate send, whose first delivery settles itself, so it is completed\.

```csharp
private System.Threading.Tasks.Task<bool> ClaimAsync(Cat.EventProcessor.Abstractions.ICatHandledMessages inbox, string holder, Cat.EventProcessor.Abstractions.CatReceiveRegistration registration, Cat.EventProcessor.Abstractions.CatIncomingMessage message, Cat.EventProcessor.CatMessageReceiver.InboxOutcome inboxOutcome, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='Cat.EventProcessor.CatMessageReceiver.ClaimAsync(Cat.EventProcessor.Abstractions.ICatHandledMessages,string,Cat.EventProcessor.Abstractions.CatReceiveRegistration,Cat.EventProcessor.Abstractions.CatIncomingMessage,Cat.EventProcessor.CatMessageReceiver.InboxOutcome,System.Threading.CancellationToken).inbox'></a>

`inbox` [ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages')

<a name='Cat.EventProcessor.CatMessageReceiver.ClaimAsync(Cat.EventProcessor.Abstractions.ICatHandledMessages,string,Cat.EventProcessor.Abstractions.CatReceiveRegistration,Cat.EventProcessor.Abstractions.CatIncomingMessage,Cat.EventProcessor.CatMessageReceiver.InboxOutcome,System.Threading.CancellationToken).holder'></a>

`holder` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.EventProcessor.CatMessageReceiver.ClaimAsync(Cat.EventProcessor.Abstractions.ICatHandledMessages,string,Cat.EventProcessor.Abstractions.CatReceiveRegistration,Cat.EventProcessor.Abstractions.CatIncomingMessage,Cat.EventProcessor.CatMessageReceiver.InboxOutcome,System.Threading.CancellationToken).registration'></a>

`registration` [CatReceiveRegistration](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveRegistration.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration')

<a name='Cat.EventProcessor.CatMessageReceiver.ClaimAsync(Cat.EventProcessor.Abstractions.ICatHandledMessages,string,Cat.EventProcessor.Abstractions.CatReceiveRegistration,Cat.EventProcessor.Abstractions.CatIncomingMessage,Cat.EventProcessor.CatMessageReceiver.InboxOutcome,System.Threading.CancellationToken).message'></a>

`message` [CatIncomingMessage](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatIncomingMessage.md 'Cat\.EventProcessor\.Abstractions\.CatIncomingMessage')

<a name='Cat.EventProcessor.CatMessageReceiver.ClaimAsync(Cat.EventProcessor.Abstractions.ICatHandledMessages,string,Cat.EventProcessor.Abstractions.CatReceiveRegistration,Cat.EventProcessor.Abstractions.CatIncomingMessage,Cat.EventProcessor.CatMessageReceiver.InboxOutcome,System.Threading.CancellationToken).inboxOutcome'></a>

`inboxOutcome` [InboxOutcome](CatMessageReceiver.InboxOutcome.md 'Cat\.EventProcessor\.CatMessageReceiver\.InboxOutcome')

<a name='Cat.EventProcessor.CatMessageReceiver.ClaimAsync(Cat.EventProcessor.Abstractions.ICatHandledMessages,string,Cat.EventProcessor.Abstractions.CatReceiveRegistration,Cat.EventProcessor.Abstractions.CatIncomingMessage,Cat.EventProcessor.CatMessageReceiver.InboxOutcome,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the handler must run, false when the message is completed without it\.