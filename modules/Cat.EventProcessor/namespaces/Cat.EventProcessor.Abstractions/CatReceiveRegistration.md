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
  
##### >> [Cat\.EventProcessor\.Abstractions Assembly](index.md 'index') >> [Cat\.EventProcessor\.Abstractions Namespace](Cat.EventProcessor.Abstractions.md 'Cat\.EventProcessor\.Abstractions')

## CatReceiveRegistration Class

A message type the service receives, with its settings\.

```csharp
public class CatReceiveRegistration
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatReceiveRegistration

| Constructors | |
| :--- | :--- |
| [CatReceiveRegistration\(Type, CatReceiveOptions\)](CatReceiveRegistration..ctor.YRMTKB5PTTP9B0K9MZEP4O9G4.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration\.CatReceiveRegistration\(System\.Type, Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\)') | Creates a registration\. |

| Properties | |
| :--- | :--- |
| [ConfigurationName](CatReceiveRegistration.ConfigurationName.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration\.ConfigurationName') | The name of the message type in the configuration, the development endpoint and the logs: [ConfigurationName](CatReceiveOptions.ConfigurationName.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.ConfigurationName'), or the class name when that is empty\. |
| [MessageType](CatReceiveRegistration.MessageType.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration\.MessageType') | The message type\. |
| [Options](CatReceiveRegistration.Options.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration\.Options') | The settings of the message type\. |
