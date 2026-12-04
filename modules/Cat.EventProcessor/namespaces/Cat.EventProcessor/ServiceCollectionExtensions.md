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
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index') >> [Cat\.EventProcessor\.Extensions Namespace](Cat.EventProcessor.Extensions.md 'Cat\.EventProcessor\.Extensions')

## ServiceCollectionExtensions Class

Registration helpers for the event processor\.

```csharp
public static class ServiceCollectionExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ServiceCollectionExtensions

| Fields | |
| :--- | :--- |
| [ConfigurationSectionName](ServiceCollectionExtensions.ConfigurationSectionName.md 'Cat\.EventProcessor\.Extensions\.ServiceCollectionExtensions\.ConfigurationSectionName') | The configuration section that holds the settings per message type, in the form `CatEventProcessor:Messages:OrderPlaced:MaxConcurrentCalls`\. The name of a message type is its class name, or [ConfigurationName](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveOptions.ConfigurationName.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.ConfigurationName') when that is set\. |

| Methods | |
| :--- | :--- |
| [AddCatEventProcessor\(this IServiceCollection, IConfiguration, Action&lt;CatEventProcessorBuilder&gt;\)](ServiceCollectionExtensions.AddCatEventProcessor.PM7EA6GDJ2N7DJRJL7KBGSO94.md 'Cat\.EventProcessor\.Extensions\.ServiceCollectionExtensions\.AddCatEventProcessor\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection, Microsoft\.Extensions\.Configuration\.IConfiguration, System\.Action\<Cat\.EventProcessor\.CatEventProcessorBuilder\>\)') | Registers the receiver and the message types the service receives\. The message types come from the code\. The settings per message type come from the code too, and the configuration wins, so whoever runs the service can change a setting without a build\. A second call adds its message types to the first, so a saga can declare its answers in a file of its own\. A message type that two calls declare throws, and so do two calls that disagree on [ApplySenderCulture\(\)](CatEventProcessorBuilder.ApplySenderCulture().md 'Cat\.EventProcessor\.CatEventProcessorBuilder\.ApplySenderCulture\(\)'), because that is one setting for the whole service\. Register a broker too, such as `Cat.EventProcessor.AzureServiceBus`, and the service request module\. The start of the service fails, for every transport, when a message type uses the inbox and no inbox is registered, or has a policy or a rule and no [ICatMessageAuthorizer](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/ICatMessageAuthorizer.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageAuthorizer') is registered\. |
| [FindInstance&lt;T&gt;\(IServiceCollection\)](ServiceCollectionExtensions.FindInstance.ECPV178QLY7VKJGMS9FVMD5WA.md 'Cat\.EventProcessor\.Extensions\.ServiceCollectionExtensions\.FindInstance\<T\>\(Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)') | |
