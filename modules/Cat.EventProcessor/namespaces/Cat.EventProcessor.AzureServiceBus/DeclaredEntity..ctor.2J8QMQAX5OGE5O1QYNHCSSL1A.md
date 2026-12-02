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
  
##### >> [Cat\.EventProcessor\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.EventProcessor\.AzureServiceBus Namespace](Cat.EventProcessor.AzureServiceBus.md 'Cat\.EventProcessor\.AzureServiceBus') >> [DeclaredEntity Class](DeclaredEntity.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity')

## DeclaredEntity\(CatReceiveRegistration, string, CatMessageKind, bool\) Constructor

Creates the entity of one declared message type\.

```csharp
public DeclaredEntity(Cat.EventProcessor.Abstractions.CatReceiveRegistration registration, string name, Cat.Messaging.Abstractions.CatMessageKind kind, bool requiresSession);
```
#### Parameters

<a name='Cat.EventProcessor.AzureServiceBus.DeclaredEntity.DeclaredEntity(Cat.EventProcessor.Abstractions.CatReceiveRegistration,string,Cat.Messaging.Abstractions.CatMessageKind,bool).registration'></a>

`registration` [CatReceiveRegistration](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveRegistration.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration')

The declared message type with its settings\.

<a name='Cat.EventProcessor.AzureServiceBus.DeclaredEntity.DeclaredEntity(Cat.EventProcessor.Abstractions.CatReceiveRegistration,string,Cat.Messaging.Abstractions.CatMessageKind,bool).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the queue or topic\.

<a name='Cat.EventProcessor.AzureServiceBus.DeclaredEntity.DeclaredEntity(Cat.EventProcessor.Abstractions.CatReceiveRegistration,string,Cat.Messaging.Abstractions.CatMessageKind,bool).kind'></a>

`kind` [CatMessageKind](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatMessageKind.md 'Cat\.Messaging\.Abstractions\.CatMessageKind')

Whether the type is read from a queue or from a subscription on a topic\.

<a name='Cat.EventProcessor.AzureServiceBus.DeclaredEntity.DeclaredEntity(Cat.EventProcessor.Abstractions.CatReceiveRegistration,string,Cat.Messaging.Abstractions.CatMessageKind,bool).requiresSession'></a>

`requiresSession` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the queue or the subscription needs sessions\.