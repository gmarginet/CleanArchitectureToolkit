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
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index') >> [Cat\.EventProcessor Namespace](Cat.EventProcessor.md 'Cat\.EventProcessor')

## CatMessageReceiver Class

Default [ICatMessageReceiver](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatMessageReceiver.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageReceiver')\.
The message is the service request itself, so there is no mapping step\.

```csharp
internal sealed class CatMessageReceiver : Cat.EventProcessor.Abstractions.ICatMessageReceiver
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatMessageReceiver

Implements [ICatMessageReceiver](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatMessageReceiver.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageReceiver')

| Constructors | |
| :--- | :--- |
| [CatMessageReceiver\(IServiceScopeFactory, ICatReceiveRegistry, CatMessageCultureOptions, ILogger&lt;CatMessageReceiver&gt;\)](CatMessageReceiver..ctor.8G00TQLVKUHB6GE8PJUTQ30H5.md 'Cat\.EventProcessor\.CatMessageReceiver\.CatMessageReceiver\(Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory, Cat\.EventProcessor\.Abstractions\.ICatReceiveRegistry, Cat\.EventProcessor\.CatMessageCultureOptions, Microsoft\.Extensions\.Logging\.ILogger\<Cat\.EventProcessor\.CatMessageReceiver\>\)') | Creates the receiver, and logs a warning for an override of the failure table that names no failure type of the toolkit\. The listener creates the receiver when the host starts, so the warning shows in the startup log\. |

| Fields | |
| :--- | :--- |
| [JsonOptions](CatMessageReceiver.JsonOptions.md 'Cat\.EventProcessor\.CatMessageReceiver\.JsonOptions') | |
| [\_cultureOptions](CatMessageReceiver._cultureOptions.md 'Cat\.EventProcessor\.CatMessageReceiver\.\_cultureOptions') | |
| [\_logger](CatMessageReceiver._logger.md 'Cat\.EventProcessor\.CatMessageReceiver\.\_logger') | |
| [\_registry](CatMessageReceiver._registry.md 'Cat\.EventProcessor\.CatMessageReceiver\.\_registry') | |
| [\_scopeFactory](CatMessageReceiver._scopeFactory.md 'Cat\.EventProcessor\.CatMessageReceiver\.\_scopeFactory') | |

| Methods | |
| :--- | :--- |
| [BeginLogScope\(IServiceProvider, CatIncomingMessage\)](CatMessageReceiver.BeginLogScope.J2OE4YR6HPJIP5OB9NT5AJBCC.md 'Cat\.EventProcessor\.CatMessageReceiver\.BeginLogScope\(System\.IServiceProvider, Cat\.EventProcessor\.Abstractions\.CatIncomingMessage\)') | |
| [ClaimAsync\(ICatHandledMessages, string, CatReceiveRegistration, CatIncomingMessage, InboxOutcome, CancellationToken\)](CatMessageReceiver.ClaimAsync.NTK0J8WZ9XK2O5S4M7UAAOMN4.md 'Cat\.EventProcessor\.CatMessageReceiver\.ClaimAsync\(Cat\.EventProcessor\.Abstractions\.ICatHandledMessages, string, Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration, Cat\.EventProcessor\.Abstractions\.CatIncomingMessage, Cat\.EventProcessor\.CatMessageReceiver\.InboxOutcome, System\.Threading\.CancellationToken\)') | Claims the message in the inbox before the handler, and marks the claim as handled so the first save of the work commits the mark\. A redelivery, with a delivery count of 2 or more, comes after a crash or a lock that ran out, so it takes over the claim of the first delivery\. A first delivery that finds a running claim is a duplicate send, whose first delivery settles itself, so it is completed\. |
| [FindRegistration\(Type\)](CatMessageReceiver.FindRegistration.JR9P15DDBMKOSN3B1M0QVMUF2.md 'Cat\.EventProcessor\.CatMessageReceiver\.FindRegistration\(System\.Type\)') | |
| [LogSkipped\(CatReceiveRegistration, CatIncomingMessage, InboxOutcome\)](CatMessageReceiver.LogSkipped.JYYCUSWOER2I5AIJQZ3QHUKM2.md 'Cat\.EventProcessor\.CatMessageReceiver\.LogSkipped\(Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration, Cat\.EventProcessor\.Abstractions\.CatIncomingMessage, Cat\.EventProcessor\.CatMessageReceiver\.InboxOutcome\)') | |
| [ReceiveAsync\(Type, CatIncomingMessage, CancellationToken\)](CatMessageReceiver.ReceiveAsync.TZBJRK81OY0USJ9WUK29A6AZ9.md 'Cat\.EventProcessor\.CatMessageReceiver\.ReceiveAsync\(System\.Type, Cat\.EventProcessor\.Abstractions\.CatIncomingMessage, System\.Threading\.CancellationToken\)') | Handles one message\. It never throws for a failure of the handler\. It returns a result instead\. |
| [ReceiveCoreAsync\(CatReceiveRegistration, CatIncomingMessage, InboxOutcome, CancellationToken\)](CatMessageReceiver.ReceiveCoreAsync.XI4YAXWR3118OL2W6KPOAZAT7.md 'Cat\.EventProcessor\.CatMessageReceiver\.ReceiveCoreAsync\(Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration, Cat\.EventProcessor\.Abstractions\.CatIncomingMessage, Cat\.EventProcessor\.CatMessageReceiver\.InboxOutcome, System\.Threading\.CancellationToken\)') | |
| [SettleInboxAsync\(ICatHandledMessages, string, string, bool, CancellationToken\)](CatMessageReceiver.SettleInboxAsync.LE4RZ2NKI809J9K6MOVWXPDTB.md 'Cat\.EventProcessor\.CatMessageReceiver\.SettleInboxAsync\(Cat\.EventProcessor\.Abstractions\.ICatHandledMessages, string, string, bool, System\.Threading\.CancellationToken\)') | After a success, saves the mark when no save of the work carried it, such as for a handler that only sends a mail or a workflow\. Other pending changes of this scope, such as an outbox row of a handler that publishes, are saved too\. After a failure, releases the claim so the retry runs\. A save after a failure would also write the changes the handler left unsaved on purpose\. |
| [WarnAboutUnknownOverrides\(\)](CatMessageReceiver.WarnAboutUnknownOverrides().md 'Cat\.EventProcessor\.CatMessageReceiver\.WarnAboutUnknownOverrides\(\)') | |
