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

## CatInboxHold Class

Holds the mark of the inbox back while work that saves more than once runs, such as a workflow of `Cat.FluentWorkflows`\.
While a hold is open, a save doesn't carry the mark\. The mark then goes out with a later save, such as the save of a saga instance,
or with the save of the receiver after the handling\.

```csharp
public static class CatInboxHold
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatInboxHold

### Remarks
Without an inbox the hold does nothing\. Holds nest: the mark stays back until the outer hold is disposed\.

| Constructors | |
| :--- | :--- |
| [CatInboxHold\(\)](CatInboxHold.CatInboxHold().md 'Cat\.Inbox\.Abstractions\.CatInboxHold\.CatInboxHold\(\)') | |

| Fields | |
| :--- | :--- |
| [Current](CatInboxHold.Current.md 'Cat\.Inbox\.Abstractions\.CatInboxHold\.Current') | |

| Properties | |
| :--- | :--- |
| [IsOpen](CatInboxHold.IsOpen.md 'Cat\.Inbox\.Abstractions\.CatInboxHold\.IsOpen') | True while a hold is open in the current flow\. |

| Methods | |
| :--- | :--- |
| [Open\(\)](CatInboxHold.Open().md 'Cat\.Inbox\.Abstractions\.CatInboxHold\.Open\(\)') | Opens a hold\. Dispose the result when the work that saves more than once is done\. |
