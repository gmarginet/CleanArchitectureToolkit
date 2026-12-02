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
  
##### >> [Cat\.Sagas\.EFCore Assembly](index.md 'index') >> [Cat\.Sagas\.EFCore Namespace](Cat.Sagas.EFCore.md 'Cat\.Sagas\.EFCore') >> [EfCoreSagaStore&lt;TDbContext&gt; Class](EfCoreSagaStore_TDbContext_.md 'Cat\.Sagas\.EFCore\.EfCoreSagaStore\<TDbContext\>')

## EfCoreSagaStore\<TDbContext\>\.FindByWaitAsync\(Guid, CancellationToken\) Method

Finds the instance that opened a wait\. It also finds it when the wait is closed, as long as the instance exists,
so the dispatcher can tell a repeated or late answer from an unknown one\.

```csharp
public System.Threading.Tasks.Task<Cat.Sagas.Abstractions.CatSagaInstance?> FindByWaitAsync(System.Guid waitId, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.FindByWaitAsync(System.Guid,System.Threading.CancellationToken).waitId'></a>

`waitId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the wait, see [WaitId](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaWait.WaitId.md 'Cat\.Sagas\.Abstractions\.CatSagaWait\.WaitId')\. A request carries it as its correlation id, and the answer copies it\.

<a name='Cat.Sagas.EFCore.EfCoreSagaStore_TDbContext_.FindByWaitAsync(System.Guid,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [FindByWaitAsync\(Guid, CancellationToken\)](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/ICatSagaStore.FindByWaitAsync.R3P8E0OTICH3OI7QX0C2I67K9.md 'Cat\.Sagas\.Abstractions\.ICatSagaStore\.FindByWaitAsync\(System\.Guid,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[CatSagaInstance](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaInstance.md 'Cat\.Sagas\.Abstractions\.CatSagaInstance')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The instance, or null when no instance opened that wait\.