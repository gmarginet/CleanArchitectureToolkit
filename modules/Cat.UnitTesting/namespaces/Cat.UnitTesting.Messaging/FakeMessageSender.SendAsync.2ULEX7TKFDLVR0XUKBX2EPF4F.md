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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.UNITTESTING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.UnitTesting\.Messaging Assembly](index.md 'index') >> [Cat\.UnitTesting\.Messaging Namespace](Cat.UnitTesting.Messaging.md 'Cat\.UnitTesting\.Messaging') >> [FakeMessageSender Class](FakeMessageSender.md 'Cat\.UnitTesting\.Messaging\.FakeMessageSender')

## FakeMessageSender\.SendAsync\(ICatCommandMessage, Nullable\<DateTimeOffset\>, CancellationToken\) Method

Records a command message as [ICatMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatMessageSender')\. Throws as the real sender does for a message that fails [CatMessageChecks](../../../Cat.Messaging/namespaces/Cat.Messaging/CatMessageChecks.md 'Cat\.Messaging\.CatMessageChecks')\.

```csharp
public System.Threading.Tasks.Task SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage message, System.Nullable<System.DateTimeOffset> scheduledAt=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.UnitTesting.Messaging.FakeMessageSender.SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).message'></a>

`message` [ICatCommandMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatCommandMessage.md 'Cat\.Messaging\.Abstractions\.ICatCommandMessage')

The command message\.

<a name='Cat.UnitTesting.Messaging.FakeMessageSender.SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).scheduledAt'></a>

`scheduledAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the caller asked to send it at, or `null` for now\.

<a name='Cat.UnitTesting.Messaging.FakeMessageSender.SendAsync(Cat.Messaging.Abstractions.ICatCommandMessage,System.Nullable_System.DateTimeOffset_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Not used\.

Implements [SendAsync\(ICatCommandMessage, Nullable&lt;DateTimeOffset&gt;, CancellationToken\)](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatSystemMessageSender.SendAsync.9G0NIHIR9HV3IFGD3MQNJRI47.md 'Cat\.Messaging\.Abstractions\.ICatSystemMessageSender\.SendAsync\(Cat\.Messaging\.Abstractions\.ICatCommandMessage,System\.Nullable\{System\.DateTimeOffset\},System\.Threading\.CancellationToken\)'), [SendAsync\(ICatCommandMessage, Nullable&lt;DateTimeOffset&gt;, CancellationToken\)](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageSender.SendAsync.OVZEFSEJM5EVI7JZG3U8EL09B.md 'Cat\.Messaging\.Abstractions\.ICatMessageSender\.SendAsync\(Cat\.Messaging\.Abstractions\.ICatCommandMessage,System\.Nullable\{System\.DateTimeOffset\},System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A completed task\.