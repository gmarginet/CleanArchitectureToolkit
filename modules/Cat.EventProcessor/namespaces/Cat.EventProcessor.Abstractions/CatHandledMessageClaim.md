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

## CatHandledMessageClaim Enum

What [ClaimAsync\(string, string, string, CancellationToken\)](ICatHandledMessages.ClaimAsync.T0S35L4ALUCMTINRMDFBVQ3G.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages\.ClaimAsync\(string, string, string, System\.Threading\.CancellationToken\)') found\.

```csharp
public enum CatHandledMessageClaim
```
### Fields

<a name='Cat.EventProcessor.Abstractions.CatHandledMessageClaim.Claimed'></a>

`Claimed` 0

The message was not seen before\. This delivery holds the claim now and runs the handler\.

<a name='Cat.EventProcessor.Abstractions.CatHandledMessageClaim.Handled'></a>

`Handled` 1

The message was handled before\. The receiver completes it without the handler\.

<a name='Cat.EventProcessor.Abstractions.CatHandledMessageClaim.Released'></a>

`Released` 2

A handling failed before and released its claim, so this delivery retries it\.

<a name='Cat.EventProcessor.Abstractions.CatHandledMessageClaim.Held'></a>

`Held` 3

Another delivery holds the claim\. It still runs, or it crashed or lost its lock\.