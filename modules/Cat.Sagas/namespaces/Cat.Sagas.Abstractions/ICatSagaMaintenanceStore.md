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

## ICatSagaMaintenanceStore Interface

The calls on the saga instances for a cleanup job and for the support team\. It sits next to [ICatSagaStore](ICatSagaStore.md 'Cat\.Sagas\.Abstractions\.ICatSagaStore'),
so a store of your own keeps working without it\. Both stores of the module implement it\.

```csharp
public interface ICatSagaMaintenanceStore
```

| Methods | |
| :--- | :--- |
| [DeleteFinishedOlderThanAsync\(DateTimeOffset, CancellationToken\)](ICatSagaMaintenanceStore.DeleteFinishedOlderThanAsync.0HBZEN9D5AQTDDN2ODEJVOPZE.md 'Cat\.Sagas\.Abstractions\.ICatSagaMaintenanceStore\.DeleteFinishedOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the completed and failed instances that were last saved before the given time, the oldest first, in batches\. The wait ids of a deleted instance go with it\. An instance that waits is never deleted\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\. |
| [GetWaitingAsync\(DateTimeOffset, int, int, CancellationToken\)](ICatSagaMaintenanceStore.GetWaitingAsync.CDRA4FSYP28T8TZZCZUMKFWMC.md 'Cat\.Sagas\.Abstractions\.ICatSagaMaintenanceStore\.GetWaitingAsync\(System\.DateTimeOffset, int, int, System\.Threading\.CancellationToken\)') | Gets the instances that wait and were last saved before the given time, the oldest first\. Use it to find a stuck saga, such as one whose request or answer got lost\. Instances with the same time come in the order of their id, so the pages do not overlap\. |
