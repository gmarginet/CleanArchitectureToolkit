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
  
##### >> [Cat\.Sagas Assembly](index.md 'index') >> [Cat\.Sagas Namespace](Cat.Sagas.md 'Cat\.Sagas') >> [CatSagaContext Class](CatSagaContext.md 'Cat\.Sagas\.CatSagaContext') >> [Snapshot Class](CatSagaContext.Snapshot.md 'Cat\.Sagas\.CatSagaContext\.Snapshot')

## Snapshot\(Guid, List\<CatPendingMessage\>, List\<CatSagaWait\>\) Constructor

```csharp
public Snapshot(System.Guid instanceId, System.Collections.Generic.List<Cat.Sagas.CatPendingMessage> pending, System.Collections.Generic.List<Cat.Sagas.Abstractions.CatSagaWait> waits);
```
#### Parameters

<a name='Cat.Sagas.CatSagaContext.Snapshot.Snapshot(System.Guid,System.Collections.Generic.List_Cat.Sagas.CatPendingMessage_,System.Collections.Generic.List_Cat.Sagas.Abstractions.CatSagaWait_).instanceId'></a>

`instanceId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='Cat.Sagas.CatSagaContext.Snapshot.Snapshot(System.Guid,System.Collections.Generic.List_Cat.Sagas.CatPendingMessage_,System.Collections.Generic.List_Cat.Sagas.Abstractions.CatSagaWait_).pending'></a>

`pending` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[CatPendingMessage](CatPendingMessage.md 'Cat\.Sagas\.CatPendingMessage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='Cat.Sagas.CatSagaContext.Snapshot.Snapshot(System.Guid,System.Collections.Generic.List_Cat.Sagas.CatPendingMessage_,System.Collections.Generic.List_Cat.Sagas.Abstractions.CatSagaWait_).waits'></a>

`waits` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[CatSagaWait](../../../Cat.Sagas/namespaces/Cat.Sagas.Abstractions/CatSagaWait.md 'Cat\.Sagas\.Abstractions\.CatSagaWait')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')