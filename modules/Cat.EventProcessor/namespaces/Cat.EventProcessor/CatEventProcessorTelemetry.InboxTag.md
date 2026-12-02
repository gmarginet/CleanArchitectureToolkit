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

## CatEventProcessorTelemetry\.InboxTag Field

The tag of the counter [MessagesName](CatEventProcessorTelemetry.MessagesName.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry\.MessagesName') that holds what the inbox did with a repeated message:
[InboxSkipped](CatEventProcessorTelemetry.InboxSkipped.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry\.InboxSkipped'), [InboxBusy](CatEventProcessorTelemetry.InboxBusy.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry\.InboxBusy'), [InboxRetried](CatEventProcessorTelemetry.InboxRetried.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry\.InboxRetried') or [InboxTakenOver](CatEventProcessorTelemetry.InboxTakenOver.md 'Cat\.EventProcessor\.CatEventProcessorTelemetry\.InboxTakenOver')\.
A message that the inbox did not see before, or a message type without the inbox, has no such tag\.

```csharp
public const string InboxTag = "cat.event_processor.inbox";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')