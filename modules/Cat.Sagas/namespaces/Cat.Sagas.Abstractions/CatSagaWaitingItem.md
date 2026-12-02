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
  
##### >> [Cat\.Sagas\.Abstractions Assembly](index.md 'index') >> [Cat\.Sagas\.Abstractions Namespace](Cat.Sagas.Abstractions.md 'Cat\.Sagas\.Abstractions')

## CatSagaWaitingItem Class

An instance that waits, as [GetWaitingAsync\(DateTimeOffset, int, int, CancellationToken\)](ICatSagaMaintenanceStore.GetWaitingAsync.CDRA4FSYP28T8TZZCZUMKFWMC.md 'Cat\.Sagas\.Abstractions\.ICatSagaMaintenanceStore\.GetWaitingAsync\(System\.DateTimeOffset, int, int, System\.Threading\.CancellationToken\)') gives it\. It leaves out the state and the checkpoint\.

```csharp
public class CatSagaWaitingItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSagaWaitingItem

| Properties | |
| :--- | :--- |
| [CreatedAt](CatSagaWaitingItem.CreatedAt.md 'Cat\.Sagas\.Abstractions\.CatSagaWaitingItem\.CreatedAt') | When the instance was created\. |
| [Id](CatSagaWaitingItem.Id.md 'Cat\.Sagas\.Abstractions\.CatSagaWaitingItem\.Id') | The id of the instance\. |
| [UpdatedAt](CatSagaWaitingItem.UpdatedAt.md 'Cat\.Sagas\.Abstractions\.CatSagaWaitingItem\.UpdatedAt') | When the instance was last saved, which is when it started to wait\. |
| [Waits](CatSagaWaitingItem.Waits.md 'Cat\.Sagas\.Abstractions\.CatSagaWaitingItem\.Waits') | The open waits as JSON, a list of [CatSagaWait](CatSagaWait.md 'Cat\.Sagas\.Abstractions\.CatSagaWait'), with the step names and the time limits\. |
| [WorkflowType](CatSagaWaitingItem.WorkflowType.md 'Cat\.Sagas\.Abstractions\.CatSagaWaitingItem\.WorkflowType') | The name of the saga, see [WorkflowType](CatSagaInstance.WorkflowType.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.WorkflowType')\. |
| [WorkflowVersion](CatSagaWaitingItem.WorkflowVersion.md 'Cat\.Sagas\.Abstractions\.CatSagaWaitingItem\.WorkflowVersion') | The version of the workflow when the instance suspended\. |
