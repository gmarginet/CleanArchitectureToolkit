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
  
##### >> [Cat\.EventProcessor\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.EventProcessor\.AzureServiceBus Namespace](Cat.EventProcessor.AzureServiceBus.md 'Cat\.EventProcessor\.AzureServiceBus')

## DeclaredEntity Class

The queue or topic of one declared message type\.

```csharp
internal sealed class DeclaredEntity
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DeclaredEntity

| Constructors | |
| :--- | :--- |
| [DeclaredEntity\(CatReceiveRegistration, string, CatMessageKind, bool\)](DeclaredEntity..ctor.2J8QMQAX5OGE5O1QYNHCSSL1A.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity\.DeclaredEntity\(Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration, string, Cat\.Messaging\.Abstractions\.CatMessageKind, bool\)') | Creates the entity of one declared message type\. |

| Properties | |
| :--- | :--- |
| [Kind](DeclaredEntity.Kind.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity\.Kind') | Whether the type is read from a queue or from a subscription on a topic\. |
| [Name](DeclaredEntity.Name.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity\.Name') | The name of the queue or topic\. |
| [Registration](DeclaredEntity.Registration.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity\.Registration') | The declared message type with its settings\. |
| [RequiresSession](DeclaredEntity.RequiresSession.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity\.RequiresSession') | Whether the queue or the subscription needs sessions\. |
