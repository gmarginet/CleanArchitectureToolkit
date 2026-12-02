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
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index') >> [Cat\.EventProcessor Namespace](Cat.EventProcessor.md 'Cat\.EventProcessor') >> [CatEventProcessorTelemetry Class](CatEventProcessorTelemetry.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry')

## CatEventProcessorTelemetry\.Record\(string, CatSettlementResult, long, Activity, string\) Method

Records the settlement of a message on the meter and on the span of the handling\.
The message type is the [ConfigurationName](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveRegistration.ConfigurationName.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration\.ConfigurationName')\. The reason is no tag, because its error codes
would make too many series\. A settlement other than `Complete` gives the span the error status\.
The inbox outcome of a repeated message goes on the counter as [InboxTag](CatEventProcessorTelemetry.InboxTag.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry\.InboxTag')\.

```csharp
internal static void Record(string messageTypeName, Cat.EventProcessor.Abstractions.CatSettlementResult result, long startTimestamp, System.Diagnostics.Activity? activity, string? inboxOutcome=null);
```
#### Parameters

<a name='Cat.EventProcessor.CatEventProcessorTelemetry.Record(string,Cat.EventProcessor.Abstractions.CatSettlementResult,long,System.Diagnostics.Activity,string).messageTypeName'></a>

`messageTypeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.EventProcessor.CatEventProcessorTelemetry.Record(string,Cat.EventProcessor.Abstractions.CatSettlementResult,long,System.Diagnostics.Activity,string).result'></a>

`result` [CatSettlementResult](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatSettlementResult.md 'Cat\.EventProcessor\.Abstractions\.CatSettlementResult')

<a name='Cat.EventProcessor.CatEventProcessorTelemetry.Record(string,Cat.EventProcessor.Abstractions.CatSettlementResult,long,System.Diagnostics.Activity,string).startTimestamp'></a>

`startTimestamp` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='Cat.EventProcessor.CatEventProcessorTelemetry.Record(string,Cat.EventProcessor.Abstractions.CatSettlementResult,long,System.Diagnostics.Activity,string).activity'></a>

`activity` [System\.Diagnostics\.Activity](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.activity 'System\.Diagnostics\.Activity')

<a name='Cat.EventProcessor.CatEventProcessorTelemetry.Record(string,Cat.EventProcessor.Abstractions.CatSettlementResult,long,System.Diagnostics.Activity,string).inboxOutcome'></a>

`inboxOutcome` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')