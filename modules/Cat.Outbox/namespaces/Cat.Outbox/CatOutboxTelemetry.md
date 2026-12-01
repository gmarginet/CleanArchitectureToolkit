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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.OUTBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Outbox Assembly](index.md 'index') >> [Cat\.Outbox Namespace](Cat.Outbox.md 'Cat\.Outbox')

## CatOutboxTelemetry Class

The metrics of the outbox sender\.

```csharp
public static class CatOutboxTelemetry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutboxTelemetry

| Constructors | |
| :--- | :--- |
| [CatOutboxTelemetry\(\)](CatOutboxTelemetry.CatOutboxTelemetry().md 'Cat\.Outbox\.CatOutboxTelemetry\.CatOutboxTelemetry\(\)') | |

| Fields | |
| :--- | :--- |
| [Messages](CatOutboxTelemetry.Messages.md 'Cat\.Outbox\.CatOutboxTelemetry\.Messages') | |
| [Meter](CatOutboxTelemetry.Meter.md 'Cat\.Outbox\.CatOutboxTelemetry\.Meter') | |
| [SourceName](CatOutboxTelemetry.SourceName.md 'Cat\.Outbox\.CatOutboxTelemetry\.SourceName') | The name of the meter\. Add it to your OpenTelemetry setup to count the sent and failed messages\. |
| [StatusFailed](CatOutboxTelemetry.StatusFailed.md 'Cat\.Outbox\.CatOutboxTelemetry\.StatusFailed') | The status of a message that the sender marked as failed\. Alert on it\. |
| [StatusRetried](CatOutboxTelemetry.StatusRetried.md 'Cat\.Outbox\.CatOutboxTelemetry\.StatusRetried') | The status of a failed try that the sender tries again later\. |
| [StatusSent](CatOutboxTelemetry.StatusSent.md 'Cat\.Outbox\.CatOutboxTelemetry\.StatusSent') | The status of a message that the transport accepted\. |

| Methods | |
| :--- | :--- |
| [RecordMessage\(string, string\)](CatOutboxTelemetry.RecordMessage.85UKUARAB33UFFE1468FU6257.md 'Cat\.Outbox\.CatOutboxTelemetry\.RecordMessage\(string, string\)') | |
