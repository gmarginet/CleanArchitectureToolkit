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
  
##### >> [Cat\.Inbox\.Abstractions Assembly](index.md 'index') >> [Cat\.Inbox\.Abstractions Namespace](Cat.Inbox.Abstractions.md 'Cat\.Inbox\.Abstractions') >> [CatInboxHandling Class](CatInboxHandling.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling')

## CatInboxHandling\.Slot Class

The state of one handling\. A store keeps its pending mark in it\.

```csharp
internal sealed class CatInboxHandling.Slot
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Slot

| Fields | |
| :--- | :--- |
| [\_closed](CatInboxHandling.Slot._closed.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.Slot\.\_closed') | |

| Properties | |
| :--- | :--- |
| [IsClosed](CatInboxHandling.Slot.IsClosed.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.Slot\.IsClosed') | True after the handling ended\. A task that the handler didn't await then sees no mark anymore\. |
| [Mark](CatInboxHandling.Slot.Mark.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.Slot\.Mark') | The pending mark that the store set, or null\. |

| Methods | |
| :--- | :--- |
| [Close\(\)](CatInboxHandling.Slot.Close().md 'Cat\.Inbox\.Abstractions\.CatInboxHandling\.Slot\.Close\(\)') | |
