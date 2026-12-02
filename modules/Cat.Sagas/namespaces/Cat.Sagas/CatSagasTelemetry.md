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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SAGAS](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Sagas Assembly](index.md 'index') >> [Cat\.Sagas Namespace](Cat.Sagas.md 'Cat\.Sagas')

## CatSagasTelemetry Class

The metrics of the sagas\. `AddCatTelemetry` of `Cat.Telemetry` exports them\.
Alert when the failed instances or the refused answers go up, and look for the stuck ones with `GetWaitingAsync`\.

```csharp
public static class CatSagasTelemetry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSagasTelemetry

| Constructors | |
| :--- | :--- |
| [CatSagasTelemetry\(\)](CatSagasTelemetry.CatSagasTelemetry().md 'Cat\.Sagas\.CatSagasTelemetry\.CatSagasTelemetry\(\)') | |

| Fields | |
| :--- | :--- |
| [Answers](CatSagasTelemetry.Answers.md 'Cat\.Sagas\.CatSagasTelemetry\.Answers') | |
| [AnswersName](CatSagasTelemetry.AnswersName.md 'Cat\.Sagas\.CatSagasTelemetry\.AnswersName') | The name of the counter of the answers that reached the dispatcher, tagged with `outcome`\. |
| [Instances](CatSagasTelemetry.Instances.md 'Cat\.Sagas\.CatSagasTelemetry\.Instances') | |
| [InstancesName](CatSagasTelemetry.InstancesName.md 'Cat\.Sagas\.CatSagasTelemetry\.InstancesName') | The name of the counter of the instances, tagged with `saga` and `status`\. |
| [Meter](CatSagasTelemetry.Meter.md 'Cat\.Sagas\.CatSagasTelemetry\.Meter') | |
| [OutcomeLate](CatSagasTelemetry.OutcomeLate.md 'Cat\.Sagas\.CatSagasTelemetry\.OutcomeLate') | The outcome of an answer that came after its saga completed or failed\. A repeated delivery of the last answer lands here too\. |
| [OutcomeRefused](CatSagasTelemetry.OutcomeRefused.md 'Cat\.Sagas\.CatSagasTelemetry\.OutcomeRefused') | The outcome of an answer that the saga did not take: no wait or instance has its id, its wait is closed, or it fits no open wait\. |
| [OutcomeResumed](CatSagasTelemetry.OutcomeResumed.md 'Cat\.Sagas\.CatSagasTelemetry\.OutcomeResumed') | The outcome of an answer that resumed its wait\. |
| [SourceName](CatSagasTelemetry.SourceName.md 'Cat\.Sagas\.CatSagasTelemetry\.SourceName') | The name of the meter\. |
| [StatusCompleted](CatSagasTelemetry.StatusCompleted.md 'Cat\.Sagas\.CatSagasTelemetry\.StatusCompleted') | The status of an instance that ran to its end\. |
| [StatusFailed](CatSagasTelemetry.StatusFailed.md 'Cat\.Sagas\.CatSagasTelemetry\.StatusFailed') | The status of an instance that ended with errors\. Alert on it\. |
| [StatusStarted](CatSagasTelemetry.StatusStarted.md 'Cat\.Sagas\.CatSagasTelemetry\.StatusStarted') | The status of an instance that the runner started\. |

| Methods | |
| :--- | :--- |
| [RecordAnswer\(string\)](CatSagasTelemetry.RecordAnswer.YLF9EIQR7RJS4FOORDZ3057ID.md 'Cat\.Sagas\.CatSagasTelemetry\.RecordAnswer\(string\)') | |
| [RecordInstance\(string, string\)](CatSagasTelemetry.RecordInstance.4A6PAAT60TBLWKNVAFU53N3S.md 'Cat\.Sagas\.CatSagasTelemetry\.RecordInstance\(string, string\)') | |
