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

## CatInMemorySagaStore Class

An [ICatSagaStore](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaStore.md 'Cat\.Sagas\.Abstractions\.ICatSagaStore') that keeps the instances in memory\. Use it for tests and for trying a saga\.
The instances are gone when the process stops, so it is no store for a real service\. Register it as a singleton\.

```csharp
public sealed class CatInMemorySagaStore : Cat.Sagas.Abstractions.ICatSagaStore, Cat.Sagas.Abstractions.ICatSagaMaintenanceStore
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatInMemorySagaStore

Implements [ICatSagaStore](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaStore.md 'Cat\.Sagas\.Abstractions\.ICatSagaStore'), [ICatSagaMaintenanceStore](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaMaintenanceStore.md 'Cat\.Sagas\.Abstractions\.ICatSagaMaintenanceStore')

| Fields | |
| :--- | :--- |
| [\_instances](CatInMemorySagaStore._instances.md 'Cat\.Sagas\.CatInMemorySagaStore\.\_instances') | |
| [\_waits](CatInMemorySagaStore._waits.md 'Cat\.Sagas\.CatInMemorySagaStore\.\_waits') | |

| Methods | |
| :--- | :--- |
| [AddAsync\(CatSagaInstance, CancellationToken\)](CatInMemorySagaStore.AddAsync.R6IX6ZUKO6D5JEBPBOJQCPGTE.md 'Cat\.Sagas\.CatInMemorySagaStore\.AddAsync\(Cat\.Sagas\.Abstractions\.CatSagaInstance, System\.Threading\.CancellationToken\)') | Saves a new instance with [Version](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.Version.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.Version') 1, and the ids of [NewWaitIds](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.NewWaitIds.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.NewWaitIds') with it\. |
| [AddWaits\(CatSagaInstance\)](CatInMemorySagaStore.AddWaits.03XJWKF0L11HLYUWHV90VRKAC.md 'Cat\.Sagas\.CatInMemorySagaStore\.AddWaits\(Cat\.Sagas\.Abstractions\.CatSagaInstance\)') | |
| [Copy\(CatSagaInstance\)](CatInMemorySagaStore.Copy.73KAGJLIVHS2TPN25796MAPK9.md 'Cat\.Sagas\.CatInMemorySagaStore\.Copy\(Cat\.Sagas\.Abstractions\.CatSagaInstance\)') | |
| [DeleteFinishedOlderThanAsync\(DateTimeOffset, CancellationToken\)](CatInMemorySagaStore.DeleteFinishedOlderThanAsync.JQRO1I5FCP1Z71LWFX5RXBOB1.md 'Cat\.Sagas\.CatInMemorySagaStore\.DeleteFinishedOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the completed and failed instances that were last saved before the given time, the oldest first, in batches\. The wait ids of a deleted instance go with it\. An instance that waits is never deleted\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\. |
| [FindAsync\(Guid, CancellationToken\)](CatInMemorySagaStore.FindAsync.70I2TXSBRYT73J2R5VKBATBP.md 'Cat\.Sagas\.CatInMemorySagaStore\.FindAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Finds an instance\. |
| [FindByWaitAsync\(Guid, CancellationToken\)](CatInMemorySagaStore.FindByWaitAsync.96UMNX2R7WU4IIUX9JPNTZEV.md 'Cat\.Sagas\.CatInMemorySagaStore\.FindByWaitAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Finds the instance that opened a wait\. It also finds it when the wait is closed, as long as the instance exists, so the dispatcher can tell a repeated or late answer from an unknown one\. |
| [GetWaitingAsync\(DateTimeOffset, int, int, CancellationToken\)](CatInMemorySagaStore.GetWaitingAsync.1FAYGT8LLI19RJXKY23MTD0D5.md 'Cat\.Sagas\.CatInMemorySagaStore\.GetWaitingAsync\(System\.DateTimeOffset, int, int, System\.Threading\.CancellationToken\)') | Gets the instances that wait and were last saved before the given time, the oldest first\. Use it to find a stuck saga, such as one whose request or answer got lost\. Instances with the same time come in the order of their id, so the pages do not overlap\. |
| [UpdateAsync\(CatSagaInstance, CancellationToken\)](CatInMemorySagaStore.UpdateAsync.27K3DPON6MGXZKMC4PHDA9FG4.md 'Cat\.Sagas\.CatInMemorySagaStore\.UpdateAsync\(Cat\.Sagas\.Abstractions\.CatSagaInstance, System\.Threading\.CancellationToken\)') | Saves the changes of an instance and raises [Version](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.Version.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.Version') by one\. It saves the ids of [NewWaitIds](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.NewWaitIds.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.NewWaitIds') in the same save, and keeps the ids it saved before\. |
