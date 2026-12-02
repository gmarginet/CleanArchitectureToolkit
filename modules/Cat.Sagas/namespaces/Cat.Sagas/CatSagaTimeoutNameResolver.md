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

## CatSagaTimeoutNameResolver Class

Wraps the name resolver of the service, so [CatSagaTimeout](CatSagaTimeout.md 'Cat\.Sagas\.CatSagaTimeout') gets the queue name that `AddCatSagasModule` was given\.
Every other message type keeps the name of the resolver it wraps\.

```csharp
internal sealed class CatSagaTimeoutNameResolver : Cat.Messaging.Abstractions.ICatMessageNameResolver
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSagaTimeoutNameResolver

Implements [ICatMessageNameResolver](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageNameResolver.md 'Cat\.Messaging\.Abstractions\.ICatMessageNameResolver')

| Constructors | |
| :--- | :--- |
| [CatSagaTimeoutNameResolver\(ICatMessageNameResolver, string\)](CatSagaTimeoutNameResolver..ctor.59A1IMXP3GB4U6HE1OEZU45Q4.md 'Cat\.Sagas\.CatSagaTimeoutNameResolver\.CatSagaTimeoutNameResolver\(Cat\.Messaging\.Abstractions\.ICatMessageNameResolver, string\)') | |

| Fields | |
| :--- | :--- |
| [\_inner](CatSagaTimeoutNameResolver._inner.md 'Cat\.Sagas\.CatSagaTimeoutNameResolver\.\_inner') | |
| [\_timeoutName](CatSagaTimeoutNameResolver._timeoutName.md 'Cat\.Sagas\.CatSagaTimeoutNameResolver\.\_timeoutName') | |

| Properties | |
| :--- | :--- |
| [Inner](CatSagaTimeoutNameResolver.Inner.md 'Cat\.Sagas\.CatSagaTimeoutNameResolver\.Inner') | |

| Methods | |
| :--- | :--- |
| [GetKind\(Type\)](CatSagaTimeoutNameResolver.GetKind.FRC986IWKV8O9Y4KQ55JCQS7E.md 'Cat\.Sagas\.CatSagaTimeoutNameResolver\.GetKind\(System\.Type\)') | Tells whether a message type is an event or a command message\. |
| [GetName\(Type\)](CatSagaTimeoutNameResolver.GetName.NRHT34ZDFUBTVOEBFVAMNEA21.md 'Cat\.Sagas\.CatSagaTimeoutNameResolver\.GetName\(System\.Type\)') | Gets the name of the queue or topic, and the subject, of a message type\. |
| [RequiresSession\(Type\)](CatSagaTimeoutNameResolver.RequiresSession.K38HL29YDUQ01V3KOZYOOCBIB.md 'Cat\.Sagas\.CatSagaTimeoutNameResolver\.RequiresSession\(System\.Type\)') | Tells whether a message type goes to an entity that needs sessions\. |
