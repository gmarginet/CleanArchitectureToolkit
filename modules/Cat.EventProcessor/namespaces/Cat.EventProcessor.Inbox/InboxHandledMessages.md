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
| [MarkHandled\(string, string\)](InboxHandledMessages.MarkHandled.H9D508EPGI2VLXP65T2X9RAD2.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.MarkHandled\(string, string\)') | |
| [SavePendingAsync\(CancellationToken\)](InboxHandledMessages.SavePendingAsync.X7ZX296KM00BGPQ7R187HHYK5.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.SavePendingAsync\(System\.Threading\.CancellationToken\)') | Saves the row of [MarkHandled\(string, string\)](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatHandledMessages.MarkHandled.V2UADE1CLQW8M7YJS2VYHCE7D.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.MarkHandled\(System\.String,System\.String\)') when the handler did not save it, such as a handler that only sends a mail\. The receiver calls it only when the handler returned a success\. A row that is already saved leaves nothing to do\. |
| [WasHandledAsync\(string, CancellationToken\)](InboxHandledMessages.WasHandledAsync.B79SADYNEIHXQ6Z9MFXFUT0N2.md 'Cat\.EventProcessor\.Inbox\.InboxHandledMessages\.WasHandledAsync\(string, System\.Threading\.CancellationToken\)') | |
