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
  
##### >> [Cat\.Sagas\.EFCore Assembly](index.md 'index') >> [Cat\.Sagas\.EFCore Namespace](Cat.Sagas.EFCore.md 'Cat\.Sagas\.EFCore')

## EfCoreSagaStore\<TDbContext\> Class

[ICatSagaStore](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaStore.md 'Cat\.Sagas\.Abstractions\.ICatSagaStore') on a `DbContext` of the service\. Every call saves at once with `SaveChangesAsync`,
            so other pending changes of the context are saved with it\. The new wait ids of an instance go into `CatSagaWaits` in the same save\.

```csharp
internal sealed class EfCoreSagaStore<TDbContext> : Cat.Sagas.Abstractions.ICatSagaStore, Cat.Sagas.Abstractions.ICatSagaMaintenanceStore
    where TDbContext : Microsoft.EntityFrameworkCore.DbContext
```
#### Type parameters

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.TDbContext'></a>

`TDbContext`

The context that holds the saga tables, see [AddCatSagas\(this ModelBuilder\)](ModelBuilderExtensions.AddCatSagas.ONPE2ELDHBFDVCG1E70SN9QN8.md 'Cat\.Sagas\.EFCore\.ModelBuilderExtensions\.AddCatSagas\(this Microsoft\.EntityFrameworkCore\.ModelBuilder\)')\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → EfCoreSagaStore\<TDbContext\>

Implements [ICatSagaStore](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaStore.md 'Cat\.Sagas\.Abstractions\.ICatSagaStore'), [ICatSagaMaintenanceStore](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaMaintenanceStore.md 'Cat\.Sagas\.Abstractions\.ICatSagaMaintenanceStore')

| Constructors | |
| :--- | :--- |
| [EfCoreSagaStore\(TDbContext\)](EfCoreSagaStore_TDbContext_..ctor.UJLT52TPJ7ZDQ4IWMLR8AWCMD.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.EfCoreSagaStore\(TDbContext\)') | Creates the store\. |

| Fields | |
| :--- | :--- |
| [DeleteChunkSize](EfCoreSagaStore_TDbContext_.DeleteChunkSize.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.DeleteChunkSize') | The most instances that one statement of the cleanup deletes\. It stays far under the 5000 locks where SQL Server locks the whole table\. |
| [\_dbContext](EfCoreSagaStore_TDbContext_._dbContext.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.\_dbContext') | |

| Properties | |
| :--- | :--- |
| [Instances](EfCoreSagaStore_TDbContext_.Instances.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.Instances') | |
| [Waits](EfCoreSagaStore_TDbContext_.Waits.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.Waits') | |

| Methods | |
| :--- | :--- |
| [AddAsync\(CatSagaInstance, CancellationToken\)](EfCoreSagaStore_TDbContext_.AddAsync.PJPLUY5R86E5DSRGSEVF0YBS1.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.AddAsync\(Cat\.Sagas\.Abstractions\.CatSagaInstance, System\.Threading\.CancellationToken\)') | Saves a new instance with [Version](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.Version.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.Version') 1, and the ids of [NewWaitIds](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.NewWaitIds.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.NewWaitIds') with it\. |
| [AddWaitRows\(CatSagaInstance\)](EfCoreSagaStore_TDbContext_.AddWaitRows.D7OIG1HL91Q3656ZPQIFHKIDD.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.AddWaitRows\(Cat\.Sagas\.Abstractions\.CatSagaInstance\)') | |
| [DeleteFinishedOlderThanAsync\(DateTimeOffset, CancellationToken\)](EfCoreSagaStore_TDbContext_.DeleteFinishedOlderThanAsync.YHKGBVBQH61ABQO9T4EMCJ0W6.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.DeleteFinishedOlderThanAsync\(System\.DateTimeOffset, System\.Threading\.CancellationToken\)') | Deletes the completed and failed instances that were last saved before the given time, the oldest first, in batches\. The wait ids of a deleted instance go with it\. An instance that waits is never deleted\. It runs at once and does not wait for a `SaveChanges`\. Call it from your own job\. |
| [Detach\(List&lt;CatSagaWaitRow&gt;\)](EfCoreSagaStore_TDbContext_.Detach.X0D1QHMUMRVOZ7L7OPGKU3JJ1.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.Detach\(System\.Collections\.Generic\.List\<Cat\.Sagas\.EFCore\.CatSagaWaitRow\>\)') | |
| [FindAsync\(Guid, CancellationToken\)](EfCoreSagaStore_TDbContext_.FindAsync.CSZERNL2D2R8Q6SKJPVWKI90D.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.FindAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Finds an instance\. |
| [FindByWaitAsync\(Guid, CancellationToken\)](EfCoreSagaStore_TDbContext_.FindByWaitAsync.3BP21CLF7J6RU9VLF2BAQSL3.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.FindByWaitAsync\(System\.Guid, System\.Threading\.CancellationToken\)') | Finds the instance that opened a wait\. It also finds it when the wait is closed, as long as the instance exists, so the dispatcher can tell a repeated or late answer from an unknown one\. |
| [GetWaitingAsync\(DateTimeOffset, int, int, CancellationToken\)](EfCoreSagaStore_TDbContext_.GetWaitingAsync.DDYQFO6D0LOY8JDKKZ2VWLV0D.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.GetWaitingAsync\(System\.DateTimeOffset, int, int, System\.Threading\.CancellationToken\)') | Gets the instances that wait and were last saved before the given time, the oldest first\. Use it to find a stuck saga, such as one whose request or answer got lost\. Instances with the same time come in the order of their id, so the pages do not overlap\. |
| [UpdateAsync\(CatSagaInstance, CancellationToken\)](EfCoreSagaStore_TDbContext_.UpdateAsync.P7UFYPIDOYSD10NSOMPIP0VFC.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>\.UpdateAsync\(Cat\.Sagas\.Abstractions\.CatSagaInstance, System\.Threading\.CancellationToken\)') | Saves the changes of an instance and raises [Version](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.Version.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.Version') by one\. It saves the ids of [NewWaitIds](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.NewWaitIds.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance\.NewWaitIds') in the same save, and keeps the ids it saved before\. |
