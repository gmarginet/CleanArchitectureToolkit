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

## ReceiveStartupCheck Class

Stops the start of the service when a message type needs something that the service did not register, for every transport\.
It runs in [StartingAsync\(CancellationToken\)](ReceiveStartupCheck.StartingAsync.JVLW0BQX9URHZI2FR9XWI8PRB.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StartingAsync\(System\.Threading\.CancellationToken\)'), which the host calls on every service before the first `StartAsync`,
so no listener takes a message first, whatever the order of the registrations is\.

```csharp
internal sealed class ReceiveStartupCheck : Microsoft.Extensions.Hosting.IHostedLifecycleService, Microsoft.Extensions.Hosting.IHostedService
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ReceiveStartupCheck

Implements [Microsoft\.Extensions\.Hosting\.IHostedLifecycleService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.ihostedlifecycleservice 'Microsoft\.Extensions\.Hosting\.IHostedLifecycleService'), [Microsoft\.Extensions\.Hosting\.IHostedService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.hosting.ihostedservice 'Microsoft\.Extensions\.Hosting\.IHostedService')

| Constructors | |
| :--- | :--- |
| [ReceiveStartupCheck\(ICatReceiveRegistry, IServiceProviderIsService\)](ReceiveStartupCheck..ctor.3EHPK5NZ9ZKZOE9QERD401XBC.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.ReceiveStartupCheck\(Cat\.EventProcessor\.Abstractions\.ICatReceiveRegistry, Microsoft\.Extensions\.DependencyInjection\.IServiceProviderIsService\)') | |

| Fields | |
| :--- | :--- |
| [\_registry](ReceiveStartupCheck._registry.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.\_registry') | |
| [\_services](ReceiveStartupCheck._services.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.\_services') | |

| Methods | |
| :--- | :--- |
| [CheckAuthorizer\(\)](ReceiveStartupCheck.CheckAuthorizer().md 'Cat\.EventProcessor\.ReceiveStartupCheck\.CheckAuthorizer\(\)') | |
| [CheckInbox\(\)](ReceiveStartupCheck.CheckInbox().md 'Cat\.EventProcessor\.ReceiveStartupCheck\.CheckInbox\(\)') | |
| [NamesOf\(Func&lt;CatReceiveOptions,bool&gt;\)](ReceiveStartupCheck.NamesOf.800TS5J2BKWFGL5WRAYXMW1A.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.NamesOf\(System\.Func\<Cat\.EventProcessor\.Abstractions\.CatReceiveOptions,bool\>\)') | |
| [StartAsync\(CancellationToken\)](ReceiveStartupCheck.StartAsync.K0O97FB04D46BRKNA2H80FWUB.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StartAsync\(System\.Threading\.CancellationToken\)') | |
| [StartedAsync\(CancellationToken\)](ReceiveStartupCheck.StartedAsync.RKFE8V0B71SYY65MP7C6YQXS5.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StartedAsync\(System\.Threading\.CancellationToken\)') | |
| [StartingAsync\(CancellationToken\)](ReceiveStartupCheck.StartingAsync.JVLW0BQX9URHZI2FR9XWI8PRB.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StartingAsync\(System\.Threading\.CancellationToken\)') | |
| [StopAsync\(CancellationToken\)](ReceiveStartupCheck.StopAsync.SI1UX2QRUA0O0FBP4FI0VGUA.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StopAsync\(System\.Threading\.CancellationToken\)') | |
| [StoppedAsync\(CancellationToken\)](ReceiveStartupCheck.StoppedAsync.PL18BCLHX5X255HOMH7UKE922.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StoppedAsync\(System\.Threading\.CancellationToken\)') | |
| [StoppingAsync\(CancellationToken\)](ReceiveStartupCheck.StoppingAsync.O7CWONCTI6MLAJFI3IWKF2EB.md 'Cat\.EventProcessor\.ReceiveStartupCheck\.StoppingAsync\(System\.Threading\.CancellationToken\)') | |
