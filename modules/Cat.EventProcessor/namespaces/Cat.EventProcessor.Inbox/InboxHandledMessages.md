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
  
##### >> [Cat\.EventProcessor\.Inbox Assembly](index.md 'index') >> [Cat\.EventProcessor\.Inbox Namespace](Cat.EventProcessor.Inbox.md 'Cat\.EventProcessor\.Inbox')

## InboxHandledMessages Class

[ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages') on top of the [ICatInboxStore](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore') of `Cat.Inbox`\.
            The key is the bare id of the message, because the bus sets a unique id per message\.

```csharp
internal sealed class InboxHandledMessages : Cat.EventProcessor.Abstractions.ICatHandledMessages
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → InboxHandledMessages

Implements [ICatHandledMessages](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages')

| Constructors | |
| :--- | :--- |
| [InboxHandledMessages\(ICatInboxStore\)](InboxHandledMessages..ctor.T9U27FQMUCMXF8FG79CRDENE2.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.InboxHandledMessages\(Cat\.Inbox\.Abstractions\.ICatInboxStore\)') | |

| Fields | |
| :--- | :--- |
| [\_store](InboxHandledMessages._store.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.\_store') | |

| Methods | |
| :--- | :--- |
| [ClaimAsync\(string, string, string, CancellationToken\)](InboxHandledMessages.ClaimAsync.LCMSU3HYPP6X70CHG7N8UHDI3.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.ClaimAsync\(string, string, string, System\.Threading\.CancellationToken\)') | Claims the message before the handler runs, in a save of its own\. The claim does not run out by time\. |
| [MarkHandled\(string\)](InboxHandledMessages.MarkHandled.LBUDF7XR2XYGNSQD6E9LJLMNB.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.MarkHandled\(string\)') | Changes the claim of this scope to handled in the unit of work of the current scope\. It does not save\. |
| [ReleaseAsync\(string, string, CancellationToken\)](InboxHandledMessages.ReleaseAsync.HXECCD10PW3CC998P4O2MIL44.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.ReleaseAsync\(string, string, System\.Threading\.CancellationToken\)') | Releases the claim after a failed or cancelled handling, so the retry runs\. It runs at once\. |
| [SavePendingAsync\(CancellationToken\)](InboxHandledMessages.SavePendingAsync.X7ZX296KM00BGPQ7R187HHYK5.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.SavePendingAsync\(System\.Threading\.CancellationToken\)') | Saves the mark of [MarkHandled\(string\)](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.MarkHandled.HKXBIKAYKFBF5W5QXYAQG23GE.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.MarkHandled\(System\.String\)') when the handler did not save it, such as a handler that only sends a mail, or a handler that ran in a scope of its own\. The receiver calls it only when the handler returned a success\. A mark that is already saved leaves nothing to do\. |
| [TakeOverAsync\(string, string, bool, CancellationToken\)](InboxHandledMessages.TakeOverAsync.NVZTEK85JVFELLVSGSVTX8BE7.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.TakeOverAsync\(string, string, bool, System\.Threading\.CancellationToken\)') | Takes over a claim that [ClaimAsync\(string, string, string, CancellationToken\)](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.ClaimAsync.T0S35L4ALUCMTINRMDFBVQ3G.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ClaimAsync\(System\.String,System\.String,System\.String,System\.Threading\.CancellationToken\)') could not get\. A released claim is taken first\. |
