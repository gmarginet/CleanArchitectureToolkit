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
| [MessagesName](CatOutboxTelemetry.MessagesName.md 'Cat\.Outbox\.CatOutboxTelemetry\.MessagesName') | The name of the counter of the messages that the sender handled, tagged with `entity` and `status`\. Alert when the count with the status [StatusFailed](CatOutboxTelemetry.StatusFailed.md 'Cat\.Outbox\.CatOutboxTelemetry\.StatusFailed') goes up\. |
| [Meter](CatOutboxTelemetry.Meter.md 'Cat\.Outbox\.CatOutboxTelemetry\.Meter') | |
| [PendingAge](CatOutboxTelemetry.PendingAge.md 'Cat\.Outbox\.CatOutboxTelemetry\.PendingAge') | |
| [PendingAgeName](CatOutboxTelemetry.PendingAgeName.md 'Cat\.Outbox\.CatOutboxTelemetry\.PendingAgeName') | The name of the gauge with the age in seconds of the oldest pending message that the sender knows, at the end of its last round\. That is the oldest message it read in the round, or the oldest message it saw fail that still tries\. It grows when a key is blocked or when the sender cannot keep up\. Only the instance that holds the lease reports it\. |
| [RoundAge](CatOutboxTelemetry.RoundAge.md 'Cat\.Outbox\.CatOutboxTelemetry\.RoundAge') | |
| [RoundAgeName](CatOutboxTelemetry.RoundAgeName.md 'Cat\.Outbox\.CatOutboxTelemetry\.RoundAgeName') | The name of the gauge with the seconds since the last round of the sender that ended without an exception\. It grows when every round fails or a send hangs\. Alert when it passes a few times the poll interval\. |
| [SourceName](CatOutboxTelemetry.SourceName.md 'Cat\.Outbox\.CatOutboxTelemetry\.SourceName') | The name of the meter\. Add it to your OpenTelemetry setup to count the sent and failed messages\. |
| [StatusFailed](CatOutboxTelemetry.StatusFailed.md 'Cat\.Outbox\.CatOutboxTelemetry\.StatusFailed') | The status of a message that the sender marked as failed\. Alert on it\. |
| [StatusRetried](CatOutboxTelemetry.StatusRetried.md 'Cat\.Outbox\.CatOutboxTelemetry\.StatusRetried') | The status of a failed try that the sender tries again later\. |
| [StatusSent](CatOutboxTelemetry.StatusSent.md 'Cat\.Outbox\.CatOutboxTelemetry\.StatusSent') | The status of a message that the transport accepted\. |
| [\_clock](CatOutboxTelemetry._clock.md 'Cat\.Outbox\.CatOutboxTelemetry\.\_clock') | |
| [\_lastRoundEndedTicks](CatOutboxTelemetry._lastRoundEndedTicks.md 'Cat\.Outbox\.CatOutboxTelemetry\.\_lastRoundEndedTicks') | |
| [\_pendingAgeBits](CatOutboxTelemetry._pendingAgeBits.md 'Cat\.Outbox\.CatOutboxTelemetry\.\_pendingAgeBits') | |

| Methods | |
| :--- | :--- |
| [ClearPendingAge\(\)](CatOutboxTelemetry.ClearPendingAge().md 'Cat\.Outbox\.CatOutboxTelemetry\.ClearPendingAge\(\)') | |
| [ObservePendingAge\(\)](CatOutboxTelemetry.ObservePendingAge().md 'Cat\.Outbox\.CatOutboxTelemetry\.ObservePendingAge\(\)') | |
| [ObserveRoundAge\(\)](CatOutboxTelemetry.ObserveRoundAge().md 'Cat\.Outbox\.CatOutboxTelemetry\.ObserveRoundAge\(\)') | |
| [RecordMessage\(string, string\)](CatOutboxTelemetry.RecordMessage.85UKUARAB33UFFE1468FU6257.md 'Cat\.Outbox\.CatOutboxTelemetry\.RecordMessage\(string, string\)') | |
| [RecordPendingAge\(double\)](CatOutboxTelemetry.RecordPendingAge.QY4G6X4ZB121ATCZGF03E9ME6.md 'Cat\.Outbox\.CatOutboxTelemetry\.RecordPendingAge\(double\)') | |
| [RecordRoundEnded\(TimeProvider\)](CatOutboxTelemetry.RecordRoundEnded.UGWESYSPCKJ2DLBJTIR9UBPI3.md 'Cat\.Outbox\.CatOutboxTelemetry\.RecordRoundEnded\(System\.TimeProvider\)') | |
