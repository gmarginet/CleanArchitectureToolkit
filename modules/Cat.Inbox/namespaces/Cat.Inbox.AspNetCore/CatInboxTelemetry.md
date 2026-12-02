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
  
##### >> [Cat\.Inbox\.AspNetCore Assembly](index.md 'index') >> [Cat\.Inbox\.AspNetCore Namespace](Cat.Inbox.AspNetCore.md 'Cat\.Inbox\.AspNetCore')

## CatInboxTelemetry Class

The meter of the endpoint filter of the inbox\.

```csharp
public static class CatInboxTelemetry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatInboxTelemetry

| Constructors | |
| :--- | :--- |
| [CatInboxTelemetry\(\)](CatInboxTelemetry.CatInboxTelemetry().md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.CatInboxTelemetry\(\)') | |

| Fields | |
| :--- | :--- |
| [Meter](CatInboxTelemetry.Meter.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.Meter') | |
| [OutcomeBusy](CatInboxTelemetry.OutcomeBusy.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.OutcomeBusy') | The outcome of a call that another copy handles right now\. The filter answers `409 Conflict`\. |
| [OutcomeRetried](CatInboxTelemetry.OutcomeRetried.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.OutcomeRetried') | The outcome of a call whose handling failed before and released its claim\. This copy retries the work\. |
| [OutcomeSkipped](CatInboxTelemetry.OutcomeSkipped.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.OutcomeSkipped') | The outcome of a call that was handled before\. The filter skips it and answers the repeat status\. |
| [OutcomeTakenOver](CatInboxTelemetry.OutcomeTakenOver.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.OutcomeTakenOver') | The outcome of a call whose claim ran out, such as after a crash\. This copy takes the claim over and runs the work again\. |
| [Repeats](CatInboxTelemetry.Repeats.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.Repeats') | |
| [RepeatsName](CatInboxTelemetry.RepeatsName.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.RepeatsName') | The name of the counter of the repeated calls, tagged with `route` and `outcome`\. A call that the inbox did not see before is not counted\. |
| [SourceName](CatInboxTelemetry.SourceName.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.SourceName') | The name of the meter\. Add it to your OpenTelemetry setup to count the repeated calls of an endpoint with `WithCatInbox`\. |

| Methods | |
| :--- | :--- |
| [RecordRepeat\(string, string\)](CatInboxTelemetry.RecordRepeat.LI2NKH1RY25HECSCMT9SYRBW8.md 'Cat\.Inbox\.AspNetCore\.CatInboxTelemetry\.RecordRepeat\(string, string\)') | |
