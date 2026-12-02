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

## DeclaredEntities Class

Works out the queue or topic of every declared message type before the listener or the topology helper calls the bus,
so a bad type never leaves the processors or the subscriptions half made\. Throws one error that names every bad type,
like `EnsureTopologyAsync` of `Cat.Messaging`\.

```csharp
internal static class DeclaredEntities
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DeclaredEntities

| Methods | |
| :--- | :--- |
| [Plan\(IEnumerable&lt;CatReceiveRegistration&gt;, ICatMessageNameResolver\)](DeclaredEntities.Plan.JYCQSTL0DWK7GUSXLIJRO1M8E.md 'Cat\.EventProcessor\.AzureServiceBus\.DeclaredEntities\.Plan\(System\.Collections\.Generic\.IEnumerable\<Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration\>, Cat\.Messaging\.Abstractions\.ICatMessageNameResolver\)') | Asks the name, the kind and the session setting of every declared message type from the name resolver\. |
