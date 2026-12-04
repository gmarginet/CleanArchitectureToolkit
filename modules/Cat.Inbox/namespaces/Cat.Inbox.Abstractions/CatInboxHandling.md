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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.INBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Inbox\.Abstractions Assembly](index.md 'index') >> [Cat\.Inbox\.Abstractions Namespace](Cat.Inbox.Abstractions.md 'Cat\.Inbox\.Abstractions')

## CatInboxHandling Class

Opens the handling of one message or call, so the mark of the inbox can follow the work into every scope that the handling opens\.
The receiver of `Cat.EventProcessor` and the endpoint filter of `Cat.Inbox.AspNetCore` open it\. A handler doesn't need it\.

```csharp
public static class CatInboxHandling
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatInboxHandling

### Remarks

Open it in the method that runs the handler, before the claim, and dispose it after the handling.
A value that an `async` method sets in an [System\.Threading\.AsyncLocal&lt;&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.asynclocal-1 'System\.Threading\.AsyncLocal\`1') is gone when that method returns, so the scope must be opened
by the method that also awaits the handler.

[MarkHandled\(string\)](ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(string\)') of a store that supports it fills the open scope. The first save of the work then carries the mark,
            also in a scope and a context of its own, such as the one of a command. After the scope is disposed, no save carries the mark anymore.

| Constructors | |
| :--- | :--- |
| [CatInboxHandling\(\)](CatInboxHandling.CatInboxHandling().md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.CatInboxHandling\(\)') | |

| Fields | |
| :--- | :--- |
| [CurrentSlot](CatInboxHandling.CurrentSlot.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.CurrentSlot') | |

| Properties | |
| :--- | :--- |
| [Current](CatInboxHandling.Current.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.Current') | The open handling of the current flow, or null when none is open\. |

| Methods | |
| :--- | :--- |
| [Begin\(\)](CatInboxHandling.Begin().md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.Begin\(\)') | Opens the handling of one message or call\. Dispose the result after the handling\. |
