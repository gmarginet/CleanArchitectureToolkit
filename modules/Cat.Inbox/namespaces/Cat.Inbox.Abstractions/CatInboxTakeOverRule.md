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

## CatInboxTakeOverRule Enum

Which claims [TakeOverAsync\(string, string, Nullable&lt;TimeSpan&gt;, CatInboxTakeOverRule, CancellationToken\)](ICatInboxStore.TakeOverAsync.S8QFU4HWEOFKK56KU12UNCLJ3.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.TakeOverAsync\(string, string, System\.Nullable\<System\.TimeSpan\>, Cat\.Inbox\.Abstractions\.CatInboxTakeOverRule, System\.Threading\.CancellationToken\)') may take over\. A released row is always taken first\.

```csharp
public enum CatInboxTakeOverRule
```
### Fields

<a name='Cat.Inbox.Abstractions.CatInboxTakeOverRule.ReleasedOnly'></a>

`ReleasedOnly` 0

Only a row that a failed handling released\.

<a name='Cat.Inbox.Abstractions.CatInboxTakeOverRule.ReleasedOrExpired'></a>

`ReleasedOrExpired` 1

A released row, or a claim that ran out by the clock of the database\. The endpoint filter uses it\.

<a name='Cat.Inbox.Abstractions.CatInboxTakeOverRule.Always'></a>

`Always` 2

A released row, or any claim that still runs\. The receiver of `Cat.EventProcessor` uses it for a redelivery,
because the bus only delivers a message again when the first delivery crashed or lost its lock\.