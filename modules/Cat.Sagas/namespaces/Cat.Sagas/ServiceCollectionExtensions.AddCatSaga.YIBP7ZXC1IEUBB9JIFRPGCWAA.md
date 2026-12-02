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

## ServiceCollectionExtensions\.AddCatSaga\<TWorkflow,TWorkflowState\>\(this IServiceCollection, string\) Method

Registers a workflow as a saga, so the runner can start it and the dispatcher can resume it\.
The workflow itself is registered by the fluent workflows module\.

```csharp
public static void AddCatSaga<TWorkflow,TWorkflowState>(this Microsoft.Extensions.DependencyInjection.IServiceCollection services, string? name=null)
    where TWorkflow : Cat.FluentWorkflows.Abstractions.ICatWorkflow<TWorkflowState>
    where TWorkflowState : class, Cat.FluentWorkflows.Abstractions.ICatWorkflowState<TWorkflowState>;
```
#### Type parameters

<a name='Cat.Sagas.Extensions.ServiceCollectionExtensions.AddCatSaga_TWorkflow,TWorkflowState_(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,string).TWorkflow'></a>

`TWorkflow`

The workflow\.

<a name='Cat.Sagas.Extensions.ServiceCollectionExtensions.AddCatSaga_TWorkflow,TWorkflowState_(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,string).TWorkflowState'></a>

`TWorkflowState`

The state of the workflow\. It must be serializable\.
#### Parameters

<a name='Cat.Sagas.Extensions.ServiceCollectionExtensions.AddCatSaga_TWorkflow,TWorkflowState_(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,string).services'></a>

`services` [Microsoft\.Extensions\.DependencyInjection\.IServiceCollection](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection 'Microsoft\.Extensions\.DependencyInjection\.IServiceCollection')

The service collection to add to\.

<a name='Cat.Sagas.Extensions.ServiceCollectionExtensions.AddCatSaga_TWorkflow,TWorkflowState_(thisMicrosoft.Extensions.DependencyInjection.IServiceCollection,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name every instance stores, so the dispatcher finds the workflow again\. Leave it empty to use the full name of the workflow class\.
Give a name when you want to be free to rename or move the class\. Never change the name while instances wait\.