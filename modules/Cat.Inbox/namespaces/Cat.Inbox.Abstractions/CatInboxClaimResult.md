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

## CatInboxClaimResult Enum

What [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](ICatInboxStore.ClaimAsync.HJZDSESP68Y387N30KLHMVUE6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ClaimAsync\(string, string, string, System\.Nullable\<System\.TimeSpan\>, System\.Threading\.CancellationToken\)') found\.

```csharp
public enum CatInboxClaimResult
```
### Fields

<a name='Cat.Inbox.Abstractions.CatInboxClaimResult.Claimed'></a>

`Claimed` 0

The row did not exist\. This copy holds the claim now and runs the work\.

<a name='Cat.Inbox.Abstractions.CatInboxClaimResult.Handled'></a>

`Handled` 1

The message was handled before\. Skip the work\.

<a name='Cat.Inbox.Abstractions.CatInboxClaimResult.Released'></a>

`Released` 2

A handling failed before and released its claim\. Take it over with [TakeOverAsync\(string, string, Nullable&lt;TimeSpan&gt;, CatInboxTakeOverRule, CancellationToken\)](ICatInboxStore.TakeOverAsync.S8QFU4HWEOFKK56KU12UNCLJ3.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.TakeOverAsync\(string, string, System\.Nullable\<System\.TimeSpan\>, Cat\.Inbox\.Abstractions\.CatInboxTakeOverRule, System\.Threading\.CancellationToken\)') to retry\.

<a name='Cat.Inbox.Abstractions.CatInboxClaimResult.Held'></a>

`Held` 3

Another copy holds the claim\. It still runs, or it crashed and its claim did not run out yet\.