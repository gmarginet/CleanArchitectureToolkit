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
  
##### >> [Cat\.Messaging\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.Messaging\.AzureServiceBus Namespace](Cat.Messaging.AzureServiceBus.md 'Cat\.Messaging\.AzureServiceBus') >> [CatServiceBusOptions Class](CatServiceBusOptions.md 'Cat\.Messaging\.AzureServiceBus\.CatServiceBusOptions')

## CatServiceBusOptions\.Credential Property

The credential that signs in to the namespace, such as `DefaultAzureCredential` or `ManagedIdentityCredential`
of the package `Azure.Identity`\. The module does not reference that package, so you pass your own\.
Used with [FullyQualifiedNamespace](CatServiceBusOptions.FullyQualifiedNamespace.md 'Cat\.Messaging\.AzureServiceBus\.CatServiceBusOptions\.FullyQualifiedNamespace') when [ConnectionString](CatServiceBusOptions.ConnectionString.md 'Cat\.Messaging\.AzureServiceBus\.CatServiceBusOptions\.ConnectionString') is empty, for both the client and the administration client\.

```csharp
public TokenCredential? Credential { get; set; }
```

#### Property Value
[Azure\.Core\.TokenCredential](https://learn.microsoft.com/en-us/dotnet/api/azure.core.tokencredential 'Azure\.Core\.TokenCredential')