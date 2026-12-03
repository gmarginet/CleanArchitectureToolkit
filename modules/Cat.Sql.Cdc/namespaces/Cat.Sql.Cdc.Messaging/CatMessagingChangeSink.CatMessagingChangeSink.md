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
  
##### >> [Cat\.Sql\.Cdc\.Messaging Assembly](index.md 'index') >> [Cat\.Sql\.Cdc\.Messaging Namespace](Cat.Sql.Cdc.Messaging.md 'Cat\.Sql\.Cdc\.Messaging') >> [CatMessagingChangeSink Class](CatMessagingChangeSink.md 'Cat\.Sql\.Cdc\.Messaging\.CatMessagingChangeSink')

## CatMessagingChangeSink Constructors

| Overloads | |
| :--- | :--- |
| [CatMessagingChangeSink\(IServiceScopeFactory\)](CatMessagingChangeSink.CatMessagingChangeSink.md#Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory) 'Cat\.Sql\.Cdc\.Messaging\.CatMessagingChangeSink\.CatMessagingChangeSink\(Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory\)') | Creates the sink that sends without a token\. |
| [CatMessagingChangeSink\(IServiceScopeFactory, CatSqlCdcMessagingOptions, IServiceProviderIsService\)](CatMessagingChangeSink.CatMessagingChangeSink.md#Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions,Microsoft.Extensions.DependencyInjection.IServiceProviderIsService) 'Cat\.Sql\.Cdc\.Messaging\.CatMessagingChangeSink\.CatMessagingChangeSink\(Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory, Cat\.Sql\.Cdc\.Messaging\.CatSqlCdcMessagingOptions, Microsoft\.Extensions\.DependencyInjection\.IServiceProviderIsService\)') | Creates the sink with its options\. |

<a name='Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory)'></a>

## CatMessagingChangeSink\(IServiceScopeFactory\) Constructor

Creates the sink that sends without a token\.

```csharp
public CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory scopeFactory);
```
#### Parameters

<a name='Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory).scopeFactory'></a>

`scopeFactory` [Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory 'Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory')

Gives a scope for every message, because the message sender is scoped\.

<a name='Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions,Microsoft.Extensions.DependencyInjection.IServiceProviderIsService)'></a>

## CatMessagingChangeSink\(IServiceScopeFactory, CatSqlCdcMessagingOptions, IServiceProviderIsService\) Constructor

Creates the sink with its options\.

```csharp
public CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory scopeFactory, Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions options, Microsoft.Extensions.DependencyInjection.IServiceProviderIsService? isService=null);
```
#### Parameters

<a name='Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions,Microsoft.Extensions.DependencyInjection.IServiceProviderIsService).scopeFactory'></a>

`scopeFactory` [Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory 'Microsoft\.Extensions\.DependencyInjection\.IServiceScopeFactory')

Gives a scope for every message, because the message sender is scoped\.

<a name='Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions,Microsoft.Extensions.DependencyInjection.IServiceProviderIsService).options'></a>

`options` [CatSqlCdcMessagingOptions](CatSqlCdcMessagingOptions.md 'Cat\.Sql\.Cdc\.Messaging\.CatSqlCdcMessagingOptions')

The options, such as the token of the messages\.

<a name='Cat.Sql.Cdc.Messaging.CatMessagingChangeSink.CatMessagingChangeSink(Microsoft.Extensions.DependencyInjection.IServiceScopeFactory,Cat.Sql.Cdc.Messaging.CatSqlCdcMessagingOptions,Microsoft.Extensions.DependencyInjection.IServiceProviderIsService).isService'></a>

`isService` [Microsoft\.Extensions\.DependencyInjection\.IServiceProviderIsService](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iserviceproviderisservice 'Microsoft\.Extensions\.DependencyInjection\.IServiceProviderIsService')

Tells whether an [ICatTokenProvider](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatTokenProvider.md 'Cat\.Messaging\.Abstractions\.ICatTokenProvider') is registered\. The container gives it\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
The options ask for the token of the system, and no [ICatTokenProvider](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatTokenProvider.md 'Cat\.Messaging\.Abstractions\.ICatTokenProvider') is registered\.