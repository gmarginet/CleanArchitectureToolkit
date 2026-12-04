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
  
##### >> [Cat\.EventProcessor\.Abstractions Assembly](index.md 'index') >> [Cat\.EventProcessor\.Abstractions Namespace](Cat.EventProcessor.Abstractions.md 'Cat\.EventProcessor\.Abstractions')

## ICatHandledMessages Interface

Remembers the messages that were handled, so the receiver can skip a message that comes again\.
The receiver asks the container for it when [UseInbox](CatReceiveOptions.UseInbox.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.UseInbox') is on\.
You do not need one for the inbox of `Cat.Inbox`: without a registration, the receiver uses the inbox store of that module,
such as the one of `AddCatInboxEfCore`\. Register an implementation of your own to replace it\.

```csharp
public interface ICatHandledMessages
```

### Remarks

The receiver claims the message with [ClaimAsync\(string, string, string, CancellationToken\)](ICatHandledMessages.ClaimAsync.T0S35L4ALUCMTINRMDFBVQ3G.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ClaimAsync\(string, string, string, System\.Threading\.CancellationToken\)') before the handler, in a save of its own, so a second copy never runs
the handler at the same moment. [MarkHandled\(string\)](ICatHandledMessages.MarkHandled.HKXBIKAYKFBF5W5QXYAQG23GE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.MarkHandled\(string\)') changes the claim to handled without a save, so the first save of the work
commits the mark with it. The receiver opens `CatInboxHandling` of `Cat.Inbox` before the claim, so the store of that module
hands the mark to the first save in any scope, such as the one of a command. A handler that saves nothing leaves the mark pending,
so the receiver calls [SavePendingAsync\(CancellationToken\)](ICatHandledMessages.SavePendingAsync.52ANXS26708BAWLXPPHZJ4HSE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.SavePendingAsync\(System\.Threading\.CancellationToken\)') after a success. After a failure the receiver calls [ReleaseAsync\(string, string, CancellationToken\)](ICatHandledMessages.ReleaseAsync.KTYLJN4TVMAP9DD2TL0XFUMA7.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ReleaseAsync\(string, string, System\.Threading\.CancellationToken\)'),
so the retry runs.

A handler saves once, or in one transaction. A handler that saves part of its work and fails afterwards runs that part again on the retry.

| Methods | |
| :--- | :--- |
| [ClaimAsync\(string, string, string, CancellationToken\)](ICatHandledMessages.ClaimAsync.T0S35L4ALUCMTINRMDFBVQ3G.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ClaimAsync\(string, string, string, System\.Threading\.CancellationToken\)') | Claims the message before the handler runs, in a save of its own\. The claim does not run out by time\. |
| [MarkHandled\(string\)](ICatHandledMessages.MarkHandled.HKXBIKAYKFBF5W5QXYAQG23GE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.MarkHandled\(string\)') | Changes the claim of this scope to handled in the unit of work of the current scope\. It does not save\. |
| [ReleaseAsync\(string, string, CancellationToken\)](ICatHandledMessages.ReleaseAsync.KTYLJN4TVMAP9DD2TL0XFUMA7.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ReleaseAsync\(string, string, System\.Threading\.CancellationToken\)') | Releases the claim after a failed or cancelled handling, so the retry runs\. It runs at once\. |
| [SavePendingAsync\(CancellationToken\)](ICatHandledMessages.SavePendingAsync.52ANXS26708BAWLXPPHZJ4HSE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.SavePendingAsync\(System\.Threading\.CancellationToken\)') | Saves the mark of [MarkHandled\(string\)](ICatHandledMessages.MarkHandled.HKXBIKAYKFBF5W5QXYAQG23GE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.MarkHandled\(string\)') when no save of the work carried it, such as for a handler that only sends a mail\. The receiver calls it only when the handler returned a success\. A mark that is already saved is not saved again, but other pending changes of the scope, such as an outbox row, are saved\. |
| [TakeOverAsync\(string, string, bool, CancellationToken\)](ICatHandledMessages.TakeOverAsync.9I4IVLSH11RP3C9UJHM5P76PE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.TakeOverAsync\(string, string, bool, System\.Threading\.CancellationToken\)') | Takes over a claim that [ClaimAsync\(string, string, string, CancellationToken\)](ICatHandledMessages.ClaimAsync.T0S35L4ALUCMTINRMDFBVQ3G.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ClaimAsync\(string, string, string, System\.Threading\.CancellationToken\)') could not get\. A released claim is taken first\. |
