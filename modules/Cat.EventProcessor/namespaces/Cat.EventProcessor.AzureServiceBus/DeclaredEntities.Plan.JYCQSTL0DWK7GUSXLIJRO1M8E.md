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
  
##### >> [Cat\.EventProcessor\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.EventProcessor\.AzureServiceBus Namespace](Cat.EventProcessor.AzureServiceBus.md 'Cat\.EventProcessor\.AzureServiceBus') >> [DeclaredEntities Class](DeclaredEntities.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntities')

## DeclaredEntities\.Plan\(IEnumerable\<CatReceiveRegistration\>, ICatMessageNameResolver\) Method

Asks the name, the kind and the session setting of every declared message type from the name resolver\.

```csharp
internal static System.Collections.Generic.IReadOnlyList<Cat.EventProcessor.AzureServiceBus.DeclaredEntity> Plan(System.Collections.Generic.IEnumerable<Cat.EventProcessor.Abstractions.CatReceiveRegistration> registrations, Cat.Messaging.Abstractions.ICatMessageNameResolver nameResolver);
```
#### Parameters

<a name='Cat.EventProcessor.AzureServiceBus.DeclaredEntities.Plan(System.Collections.Generic.IEnumerable_Cat.EventProcessor.Abstractions.CatReceiveRegistration_,Cat.Messaging.Abstractions.ICatMessageNameResolver).registrations'></a>

`registrations` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[CatReceiveRegistration](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveRegistration.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The declared message types\.

<a name='Cat.EventProcessor.AzureServiceBus.DeclaredEntities.Plan(System.Collections.Generic.IEnumerable_Cat.EventProcessor.Abstractions.CatReceiveRegistration_,Cat.Messaging.Abstractions.ICatMessageNameResolver).nameResolver'></a>

`nameResolver` [ICatMessageNameResolver](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageNameResolver.md 'Cat\.Messaging\.Abstractions\.ICatMessageNameResolver')

The name resolver of the service, which a developer can replace\.

#### Returns
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DeclaredEntity](DeclaredEntity.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntity')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')  
One entity per declared message type, in the order of the declaration\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
A message type cannot get a queue or topic\. The error names every bad type\.