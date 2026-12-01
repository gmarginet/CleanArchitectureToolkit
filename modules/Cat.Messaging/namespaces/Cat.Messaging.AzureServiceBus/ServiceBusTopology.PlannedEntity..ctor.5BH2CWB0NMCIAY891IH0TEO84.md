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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.MESSAGING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Messaging\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.Messaging\.AzureServiceBus Namespace](Cat.Messaging.AzureServiceBus.md 'Cat\.Messaging\.AzureServiceBus') >> [ServiceBusTopology Class](ServiceBusTopology.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology') >> [PlannedEntity Class](ServiceBusTopology.PlannedEntity.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.PlannedEntity')

## PlannedEntity\(string, CatMessageKind, bool\) Constructor

A queue or topic that [EnsureTopologyAsync\(IEnumerable&lt;Assembly&gt;, CancellationToken\)](ServiceBusTopology.EnsureTopologyAsync.1UCAPUUBWV8EVRODQDHE2W213.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.EnsureTopologyAsync\(System\.Collections\.Generic\.IEnumerable\<System\.Reflection\.Assembly\>, System\.Threading\.CancellationToken\)') makes when it does not exist\.

```csharp
public PlannedEntity(string Name, Cat.Messaging.Abstractions.CatMessageKind Kind, bool RequiresSession);
```
#### Parameters

<a name='Cat.Messaging.AzureServiceBus.ServiceBusTopology.PlannedEntity.PlannedEntity(string,Cat.Messaging.Abstractions.CatMessageKind,bool).Name'></a>

`Name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.Messaging.AzureServiceBus.ServiceBusTopology.PlannedEntity.PlannedEntity(string,Cat.Messaging.Abstractions.CatMessageKind,bool).Kind'></a>

`Kind` [CatMessageKind](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatMessageKind.md 'Cat\.Messaging\.Abstractions\.CatMessageKind')

<a name='Cat.Messaging.AzureServiceBus.ServiceBusTopology.PlannedEntity.PlannedEntity(string,Cat.Messaging.Abstractions.CatMessageKind,bool).RequiresSession'></a>

`RequiresSession` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')