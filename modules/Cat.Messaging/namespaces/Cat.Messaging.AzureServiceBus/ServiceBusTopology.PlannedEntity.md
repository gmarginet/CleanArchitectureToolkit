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
  
##### >> [Cat\.Messaging\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.Messaging\.AzureServiceBus Namespace](Cat.Messaging.AzureServiceBus.md 'Cat\.Messaging\.AzureServiceBus') >> [ServiceBusTopology Class](ServiceBusTopology.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology')

## ServiceBusTopology\.PlannedEntity Class

A queue or topic that [EnsureTopologyAsync\(IEnumerable&lt;Assembly&gt;, CancellationToken\)](ServiceBusTopology.EnsureTopologyAsync.1UCAPUUBWV8EVRODQDHE2W213.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.EnsureTopologyAsync\(System\.Collections\.Generic\.IEnumerable\<System\.Reflection\.Assembly\>, System\.Threading\.CancellationToken\)') makes when it does not exist\.

```csharp
internal sealed record ServiceBusTopology.PlannedEntity : System.IEquatable<Cat.Messaging.AzureServiceBus.ServiceBusTopology.PlannedEntity>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → PlannedEntity

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PlannedEntity](ServiceBusTopology.PlannedEntity.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.PlannedEntity')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PlannedEntity\(string, CatMessageKind, bool\)](ServiceBusTopology.PlannedEntity..ctor.5BH2CWB0NMCIAY891IH0TEO84.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.PlannedEntity\.PlannedEntity\(string, Cat\.Messaging\.Abstractions\.CatMessageKind, bool\)') | A queue or topic that [EnsureTopologyAsync\(IEnumerable&lt;Assembly&gt;, CancellationToken\)](ServiceBusTopology.EnsureTopologyAsync.1UCAPUUBWV8EVRODQDHE2W213.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.EnsureTopologyAsync\(System\.Collections\.Generic\.IEnumerable\<System\.Reflection\.Assembly\>, System\.Threading\.CancellationToken\)') makes when it does not exist\. |

| Properties | |
| :--- | :--- |
| [Kind](ServiceBusTopology.PlannedEntity.Kind.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.PlannedEntity\.Kind') | |
| [Name](ServiceBusTopology.PlannedEntity.Name.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.PlannedEntity\.Name') | |
| [RequiresSession](ServiceBusTopology.PlannedEntity.RequiresSession.md 'Cat\.Messaging\.AzureServiceBus\.ServiceBusTopology\.PlannedEntity\.RequiresSession') | |
