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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SAGAS](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Sagas Assembly](index.md 'index') >> [Cat\.Sagas\.Extensions Namespace](Cat.Sagas.Extensions.md 'Cat\.Sagas\.Extensions') >> [ServiceCollectionExtensions Class](ServiceCollectionExtensions.md 'Cat\.Sagas\.Extensions\.ServiceCollectionExtensions')

## ServiceCollectionExtensions\.AddCatSagasModule\(this IServiceCollection, string\) Method

Registers the runner, the dispatcher, the JSON serializer and the wait step\.
Register a store too, such as [AddCatSagasInMemoryStore\(this IServiceCollection\)](ServiceCollectionExtensions.AddCatSagasInMemoryStore.B2MOAM061L9HSJARSDPW3UH7C.md 'Cat\.Sagas\.Extensions\.ServiceCollectionExtensions\.AddCatSagasInMemoryStore\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)')\. The module needs the fluent workflows module and the messaging module as well\.
Call it after `AddCatMessagingModule`, because it wraps the name resolver of the messaging module, so [CatSagaTimeout](CatSagaTimeout.md 'Cat\.Sagas\.CatSagaTimeout')
goes to the queue of this service\.

```csharp
public static void AddCatSagasModule(this Microsoft.Extensions.DependencyInjection.IServiceCollection services, string timeoutQueueName);
```
#### Parameters

<a name='Cat.Sagas.Extensions.ServiceCollectionExtensions.AddCatSagasModule(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,string).services'></a>

`services` [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')

The service collection to add to\.

<a name='Cat.Sagas.Extensions.ServiceCollectionExtensions.AddCatSagasModule(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,string).timeoutQueueName'></a>

`timeoutQueueName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the queue of the timeout messages of this service, such as `Orders.SagaTimeout`\. Every service with sagas needs a name of its own,
or the services take each other's timeouts\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The name is empty or longer than 260 characters\.