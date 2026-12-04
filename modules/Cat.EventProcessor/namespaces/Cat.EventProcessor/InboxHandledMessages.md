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
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index') >> [Cat\.EventProcessor Namespace](Cat.EventProcessor.md 'Cat\.EventProcessor')

## InboxHandledMessages Class

[ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages') on top of the [ICatInboxStore](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore') of `Cat.Inbox`\.
            The receiver uses it when the service registers no [ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages') of its own\.
            The key is the bare id of the message, because the bus sets a unique id per message\.

```csharp
internal sealed class InboxHandledMessages : Cat.EventProcessor.Abstractions.ICatHandledMessages
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → InboxHandledMessages

Implements [ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages')

| Constructors | |
| :--- | :--- |
| [InboxHandledMessages\(ICatInboxStore\)](InboxHandledMessages..ctor.94RI9B4U4X2NL8HMXEE1V0OG5.md 'Cat\.EventProcessor\.InboxHandledMessages\.InboxHandledMessages\(Cat\.Inbox\.Abstractions\.ICatInboxStore\)') | |

| Fields | |
| :--- | :--- |
| [\_store](InboxHandledMessages._store.md 'Cat\.EventProcessor\.InboxHandledMessages\.\_store') | |

| Methods | |
| :--- | :--- |
| [ClaimAsync\(string, string, string, CancellationToken\)](InboxHandledMessages.ClaimAsync.MHSWCJDYFLXT993ESYAKIVZMD.md 'Cat\.EventProcessor\.InboxHandledMessages\.ClaimAsync\(string, string, string, System\.Threading\.CancellationToken\)') | Claims the message before the handler runs, in a save of its own\. The claim does not run out by time\. |
| [MarkHandled\(string\)](InboxHandledMessages.MarkHandled.GMH75I40J2YJ241K1UT7530V8.md 'Cat\.EventProcessor\.InboxHandledMessages\.MarkHandled\(string\)') | Changes the claim of this scope to handled in the unit of work of the current scope\. It does not save\. |
| [ReleaseAsync\(string, string, CancellationToken\)](InboxHandledMessages.ReleaseAsync.MZKAWMCHDIV4R45I4VDQXR529.md 'Cat\.EventProcessor\.InboxHandledMessages\.ReleaseAsync\(string, string, System\.Threading\.CancellationToken\)') | Releases the claim after a failed or cancelled handling, so the retry runs\. It runs at once\. |
| [SavePendingAsync\(CancellationToken\)](InboxHandledMessages.SavePendingAsync.4BGB44Z4S9LAQTNTZSY5ZRKM9.md 'Cat\.EventProcessor\.InboxHandledMessages\.SavePendingAsync\(System\.Threading\.CancellationToken\)') | Saves the mark of [MarkHandled\(string\)](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.MarkHandled.HKXBIKAYKFBF5W5QXYAQG23GE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.MarkHandled\(System\.String\)') when no save of the work carried it, such as for a handler that only sends a mail\. The receiver calls it only when the handler returned a success\. A mark that is already saved is not saved again, but other pending changes of the scope, such as an outbox row, are saved\. |
| [TakeOverAsync\(string, string, bool, CancellationToken\)](InboxHandledMessages.TakeOverAsync.2H6MQAJSG1HU1R7ZP16GB5G86.md 'Cat\.EventProcessor\.InboxHandledMessages\.TakeOverAsync\(string, string, bool, System\.Threading\.CancellationToken\)') | Takes over a claim that [ClaimAsync\(string, string, string, CancellationToken\)](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.ClaimAsync.T0S35L4ALUCMTINRMDFBVQ3G.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ClaimAsync\(System\.String,System\.String,System\.String,System\.Threading\.CancellationToken\)') could not get\. A released claim is taken first\. |
