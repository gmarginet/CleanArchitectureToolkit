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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.MESSAGING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Messaging Assembly](index.md 'index') >> [Cat\.Messaging Namespace](Cat.Messaging.md 'Cat\.Messaging') >> [CatDirectMessageSender Class](CatDirectMessageSender.md 'Cat\.Messaging\.CatDirectMessageSender')

## CatDirectMessageSender\.SendNowAsync\(ICatMessage, CatMessageKind, Nullable\<CatTokenSubject\>, CancellationToken\) Method

```csharp
private System.Threading.Tasks.Task SendNowAsync(Cat.Messaging.Abstractions.ICatMessage message, Cat.Messaging.Abstractions.CatMessageKind kind, System.Nullable<Cat.Messaging.Abstractions.CatTokenSubject> tokenSubject, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='Cat.Messaging.CatDirectMessageSender.SendNowAsync(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_Cat.Messaging.Abstractions.CatTokenSubject_,System.Threading.CancellationToken).message'></a>

`message` [ICatMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessage.md 'Cat\.Messaging\.Abstractions\.ICatMessage')

<a name='Cat.Messaging.CatDirectMessageSender.SendNowAsync(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_Cat.Messaging.Abstractions.CatTokenSubject_,System.Threading.CancellationToken).kind'></a>

`kind` [CatMessageKind](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatMessageKind.md 'Cat\.Messaging\.Abstractions\.CatMessageKind')

<a name='Cat.Messaging.CatDirectMessageSender.SendNowAsync(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_Cat.Messaging.Abstractions.CatTokenSubject_,System.Threading.CancellationToken).tokenSubject'></a>

`tokenSubject` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[CatTokenSubject](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatTokenSubject.md 'Cat\.Messaging\.Abstractions\.CatTokenSubject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='Cat.Messaging.CatDirectMessageSender.SendNowAsync(Cat.Messaging.Abstractions.ICatMessage,Cat.Messaging.Abstractions.CatMessageKind,System.Nullable_Cat.Messaging.Abstractions.CatTokenSubject_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')