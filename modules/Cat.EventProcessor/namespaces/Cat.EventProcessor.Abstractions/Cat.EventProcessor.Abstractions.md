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
  
##### >> [Cat\.EventProcessor\.Abstractions Assembly](index.md 'index')

## Cat\.EventProcessor\.Abstractions Namespace

The contracts of the event processor: the incoming message, the settlement of a message, the receiver, the contract of the inbox store and the settings per message type\.
A broker project, such as the one for Azure Service Bus, calls the receiver and settles the message with the result\.

| Classes | |
| :--- | :--- |
| [CatAuthorizationResult](CatAuthorizationResult.md 'Cat\.EventProcessor\.Abstractions\.CatAuthorizationResult') | The answer of the authorization of a message\. |
| [CatIncomingMessage](CatIncomingMessage.md 'Cat\.EventProcessor\.Abstractions\.CatIncomingMessage') | A message that arrived from the broker, before it is turned into a service request\. It knows nothing about a specific broker\. |
| [CatMessageContext](CatMessageContext.md 'Cat\.EventProcessor\.Abstractions\.CatMessageContext') | The message that is being handled right now\. Code in the handler pipeline, such as the inbox decorator, reads it\. It is empty when a service request does not come from a message, for example from an HTTP call\. |
| [CatMessageContext\.Scope](CatMessageContext.Scope.md 'Cat\.EventProcessor\.Abstractions\.CatMessageContext\.Scope') | |
| [CatMessageContextData](CatMessageContextData.md 'Cat\.EventProcessor\.Abstractions\.CatMessageContextData') | The data of the message that is being handled\. |
| [CatReceiveOptions](CatReceiveOptions.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions') | The settings of one declared message type\. Set them in code, and the configuration of the service can change them\. |
| [CatReceiveRegistration](CatReceiveRegistration.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration') | A message type the service receives, with its settings\. |
| [CatSettlementResult](CatSettlementResult.md 'Cat\.EventProcessor\.Abstractions\.CatSettlementResult') | The outcome of handling one message: what to do with it, and why\. |

| Interfaces | |
| :--- | :--- |
| [ICatHandledMessages](ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages') | Remembers the messages that were handled, so the receiver can skip a message that comes again\. The receiver asks the container for it when [UseInbox](CatReceiveOptions.UseInbox.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.UseInbox') is on\. You do not need one for the inbox of `Cat.Inbox`: without a registration, the receiver uses the inbox store of that module, such as the one of `AddCatInboxEfCore`\. Register an implementation of your own to replace it\. |
| [ICatMessageAuthorizer](ICatMessageAuthorizer.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageAuthorizer') | Checks who sent a message and whether the message type allows that caller\. The receiver calls it before the handler runs\. It is scoped, and it is resolved from the scope of the message, so it can set the user of that scope\. A service without an implementation runs its messages without a user, and its start fails when a message type has a policy or a rule\. The implementation lives in an optional project, such as `Cat.EventProcessor.Authorization`\. |
| [ICatMessageReceiver](ICatMessageReceiver.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageReceiver') | Turns one incoming message into a service request, runs it and tells the broker what to do with the message\. |
| [ICatReceiveRegistry](ICatReceiveRegistry.md 'Cat\.EventProcessor\.Abstractions\.ICatReceiveRegistry') | The message types the service receives, as declared when the event processor is registered in the API project\. |

| Enums | |
| :--- | :--- |
| [CatHandledMessageClaim](CatHandledMessageClaim.md 'Cat\.EventProcessor\.Abstractions\.CatHandledMessageClaim') | What [ClaimAsync\(string, string, string, CancellationToken\)](ICatHandledMessages.ClaimAsync.T0S35L4ALUCMTINRMDFBVQ3G.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ClaimAsync\(string, string, string, System\.Threading\.CancellationToken\)') found\. |
| [CatHandledMessageTakeOver](CatHandledMessageTakeOver.md 'Cat\.EventProcessor\.Abstractions\.CatHandledMessageTakeOver') | What [TakeOverAsync\(string, string, bool, CancellationToken\)](ICatHandledMessages.TakeOverAsync.9I4IVLSH11RP3C9UJHM5P76PE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.TakeOverAsync\(string, string, bool, System\.Threading\.CancellationToken\)') took\. |
| [CatSettlement](CatSettlement.md 'Cat\.EventProcessor\.Abstractions\.CatSettlement') | What the broker does with a message after the service handled it\. |
