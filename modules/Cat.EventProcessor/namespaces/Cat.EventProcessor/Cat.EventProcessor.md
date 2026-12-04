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
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index')

## Cat\.EventProcessor Namespace

Provides the default [ICatMessageReceiver](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatMessageReceiver.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageReceiver')\.
It reads the message as a service request, runs it through the service request processor and applies the failure table\.

| Classes | |
| :--- | :--- |
| [CatEventProcessorBuilder](CatEventProcessorBuilder.md 'Cat\.EventProcessor\.CatEventProcessorBuilder') | Declares the message types a service receives\. Use it where the API project registers the event processor, like you define the endpoints of an API\. |
| [CatEventProcessorTelemetry](CatEventProcessorTelemetry.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry') | The trace source and the meter of the event processor\. |
| [CatFailureTable](CatFailureTable.md 'Cat\.EventProcessor\.CatFailureTable') | Turns the response of a handler into an action on the message\. A succeeded response completes the message\. `InternalServerError` abandons it, so the bus delivers it again\. Every other failure dead letters it at once, because trying again gives the same answer\. The settings of the message type can override the table per response type\. |
| [CatMessageCultureOptions](CatMessageCultureOptions.md 'Cat\.EventProcessor\.CatMessageCultureOptions') | Holds the choice of the service to apply the culture of the sender\. Set by [ApplySenderCulture\(\)](CatEventProcessorBuilder.ApplySenderCulture().md 'Cat\.EventProcessor\.CatEventProcessorBuilder\.ApplySenderCulture\(\)')\. |
| [CatMessageReceiver](CatMessageReceiver.md 'Cat\.EventProcessor\.CatMessageReceiver') | Default [ICatMessageReceiver](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatMessageReceiver.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageReceiver')\. The message is the service request itself, so there is no mapping step\. |
| [CatMessageReceiver\.InboxOutcome](CatMessageReceiver.InboxOutcome.md 'Cat\.EventProcessor\.CatMessageReceiver\.InboxOutcome') | What the inbox did with a repeated message, for the tag of the meter\. Null for a message the inbox did not see before\. |
| [CatSenderCultureScope](CatSenderCultureScope.md 'Cat\.EventProcessor\.CatSenderCultureScope') | Sets the culture of the sender for the handling of one message and puts the old culture back when it ends\. |
| [InboxHandledMessages](InboxHandledMessages.md 'Cat\.EventProcessor\.InboxHandledMessages') | [ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages') on top of the [ICatInboxStore](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore') of `Cat.Inbox`\.             The receiver uses it when the service registers no [ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages') of its own\.             The key is the bare id of the message, because the bus sets a unique id per message\. |
| [ReceiveRegistry](ReceiveRegistry.md 'Cat\.EventProcessor\.ReceiveRegistry') | Default [ICatReceiveRegistry](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatReceiveRegistry.md 'Cat\.EventProcessor\.Abstractions\.ICatReceiveRegistry')\. Every call to `AddCatEventProcessor` adds its message types to the one registry of the service\. |
| [ReceiveStartupCheck](ReceiveStartupCheck.md 'Cat\.EventProcessor\.ReceiveStartupCheck') | Stops the start of the service when a message type needs something that the service did not register, for every transport\. It runs in [StartingAsync\(CancellationToken\)](ReceiveStartupCheck.StartingAsync.JVLW0BQX9URHZI2FR9XWI8PRB.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StartingAsync\(System\.Threading\.CancellationToken\)'), which the host calls on every service before the first `StartAsync`, so no listener takes a message first, whatever the order of the registrations is\. |
