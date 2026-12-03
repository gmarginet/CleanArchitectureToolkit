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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SQL.CDC](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Sql\.Cdc\.Messaging Assembly](index.md 'index') >> [Cat\.Sql\.Cdc\.Messaging\.Extensions Namespace](Cat.Sql.Cdc.Messaging.Extensions.md 'Cat\.Sql\.Cdc\.Messaging\.Extensions') >> [ServiceCollectionExtensions Class](ServiceCollectionExtensions.md 'Cat\.Sql\.Cdc\.Messaging\.Extensions\.ServiceCollectionExtensions')

## ServiceCollectionExtensions\.AddCatSqlCdcMessaging\(this IServiceCollection, Action\<CatSqlCdcMessagingOptions\>\) Method

Registers the sink that sends every change as an event message through `ICatDirectMessageSender`\.
It sends straight to the transport and never through the outbox, also when `Cat.Outbox` is on\.
Register `Cat.Messaging` as well\.

```csharp
public static Microsoft.Extensions.DependencyInjection.IServiceCollection AddCatSqlCdcMessaging(this Microsoft.Extensions.DependencyInjection.IServiceCollection services, System.Action<Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions>? configure=null);
```
#### Parameters

<a name='Cat.Sql.Cdc.Messaging.Extensions.ServiceCollectionExtensions.AddCatSqlCdcMessaging(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,System.Action_Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions_).services'></a>

`services` [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')

The service collection to add to\.

<a name='Cat.Sql.Cdc.Messaging.Extensions.ServiceCollectionExtensions.AddCatSqlCdcMessaging(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,System.Action_Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions_).configure'></a>

`configure` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[CatSqlCdcMessagingOptions](CatSqlCdcMessagingOptions.md 'Cat\.Sql\.Cdc\.Messaging\.CatSqlCdcMessagingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

Sets the options, such as the token of the messages\. Optional\.

#### Returns
[Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')  
The service collection\.