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
  
##### >> [Cat\.Sagas Assembly](index.md 'index') >> [Cat\.Sagas Namespace](Cat.Sagas.md 'Cat\.Sagas')

## CatSagaRunner Class

Default [ICatSagaRunner](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaRunner.md 'Cat\.Sagas\.Abstractions\.ICatSagaRunner')\.

```csharp
internal sealed class CatSagaRunner : Cat.Sagas.Abstractions.ICatSagaRunner
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSagaRunner

Implements [ICatSagaRunner](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaRunner.md 'Cat\.Sagas\.Abstractions\.ICatSagaRunner')

| Constructors | |
| :--- | :--- |
| [CatSagaRunner\(ICatWorkflowProcessor, CatSagaRegistry, CatSagaContext, CatSagaEngine\)](CatSagaRunner..ctor.ZRUQPR94IOU31XVUVH32L8A26.md 'Cat\.Sagas\.CatSagaRunner\.CatSagaRunner\(Cat\.FluentWorkflows\.Abstractions\.ICatWorkflowProcessor, Cat\.Sagas\.CatSagaRegistry, Cat\.Sagas\.CatSagaContext, Cat\.Sagas\.CatSagaEngine\)') | |

| Fields | |
| :--- | :--- |
| [\_context](CatSagaRunner._context.md 'Cat\.Sagas\.CatSagaRunner\.\_context') | |
| [\_engine](CatSagaRunner._engine.md 'Cat\.Sagas\.CatSagaRunner\.\_engine') | |
| [\_processor](CatSagaRunner._processor.md 'Cat\.Sagas\.CatSagaRunner\.\_processor') | |
| [\_registry](CatSagaRunner._registry.md 'Cat\.Sagas\.CatSagaRunner\.\_registry') | |

| Methods | |
| :--- | :--- |
| [StartAsync&lt;TWorkflow,TWorkflowState&gt;\(TWorkflowState, Nullable&lt;Guid&gt;, CancellationToken\)](CatSagaRunner.StartAsync.IIJ9SJKND08TSZCBLARN7W6N2.md 'Cat\.Sagas\.CatSagaRunner\.StartAsync\<TWorkflow,TWorkflowState\>\(TWorkflowState, System\.Nullable\<System\.Guid\>, System\.Threading\.CancellationToken\)') | Runs the workflow on the state\. The workflow must be registered with `AddCatSaga`\. A step of another saga can call it to start a child saga\. The context of the outer saga comes back when the child is saved\. |
