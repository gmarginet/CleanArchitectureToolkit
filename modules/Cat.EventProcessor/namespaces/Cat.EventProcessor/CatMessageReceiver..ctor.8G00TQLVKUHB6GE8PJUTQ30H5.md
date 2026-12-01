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
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index') >> [Cat\.EventProcessor Namespace](Cat.EventProcessor.md 'Cat\.EventProcessor') >> [CatMessageReceiver Class](CatMessageReceiver.md 'Cat\.EventProcessor\.CatMessageReceiver')

## CatMessageReceiver\(IServiceScopeFactory, ICatReceiveRegistry, CatMessageCultureOptions, ILogger\<CatMessageReceiver\>\) Constructor

Creates the receiver, and logs a warning for an override of the failure table that names no failure type of the toolkit\.
The listener creates the receiver when the host starts, so the warning shows in the startup log\.

```csharp
public CatMessageReceiver(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory scopeFactory, Cat.EventProcessor.Abstractions.ICatReceiveRegistry registry, Cat.EventProcessor.CatMessageCultureOptions cultureOptions, Microsoft.Extensions.Logging.ILogger<Cat.EventProcessor.CatMessageReceiver>? logger=null);
```
#### Parameters

<a name='Cat.EventProcessor.CatMessageReceiver.CatMessageReceiver(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.EventProcessor.Abstractions.ICatReceiveRegistry,Cat.EventProcessor.CatMessageCultureOptions,Microsoft.Extensions.Logging.ILogger_Cat.EventProcessor.CatMessageReceiver_).scopeFactory'></a>

`scopeFactory` [Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory 'Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory')

Opens a scope per message, because the service request processor is scoped\.

<a name='Cat.EventProcessor.CatMessageReceiver.CatMessageReceiver(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.EventProcessor.Abstractions.ICatReceiveRegistry,Cat.EventProcessor.CatMessageCultureOptions,Microsoft.Extensions.Logging.ILogger_Cat.EventProcessor.CatMessageReceiver_).registry'></a>

`registry` [ICatReceiveRegistry](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatReceiveRegistry.md 'Cat\.EventProcessor\.Abstractions\.ICatReceiveRegistry')

Holds the settings of the declared message types\.

<a name='Cat.EventProcessor.CatMessageReceiver.CatMessageReceiver(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.EventProcessor.Abstractions.ICatReceiveRegistry,Cat.EventProcessor.CatMessageCultureOptions,Microsoft.Extensions.Logging.ILogger_Cat.EventProcessor.CatMessageReceiver_).cultureOptions'></a>

`cultureOptions` [CatMessageCultureOptions](CatMessageCultureOptions.md 'Cat\.EventProcessor\.CatMessageCultureOptions')

Tells whether the culture of the sender is applied\.

<a name='Cat.EventProcessor.CatMessageReceiver.CatMessageReceiver(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.EventProcessor.Abstractions.ICatReceiveRegistry,Cat.EventProcessor.CatMessageCultureOptions,Microsoft.Extensions.Logging.ILogger_Cat.EventProcessor.CatMessageReceiver_).logger'></a>

`logger` [Microsoft\.Extensions\.Logging\.ILogger&lt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.ilogger-1 'Microsoft\.Extensions\.Logging\.ILogger\`1')[CatMessageReceiver](CatMessageReceiver.md 'Cat\.EventProcessor\.CatMessageReceiver')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.logging.ilogger-1 'Microsoft\.Extensions\.Logging\.ILogger\`1')

Logs an exception of a handler\. Null when the service registers no logging\.