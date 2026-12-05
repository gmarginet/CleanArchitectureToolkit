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

## CatSagaSinkCheck Class

Tells whether the registered [ICatOutgoingMessageSink](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatOutgoingMessageSink.md 'Cat\.Messaging\.Abstractions\.ICatOutgoingMessageSink') is an [ICatStoringMessageSink](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatStoringMessageSink.md 'Cat\.Messaging\.Abstractions\.ICatStoringMessageSink')\.
It reads the registration and builds the sink only when the registration is a factory, so a test with a fake sender
needs nothing that the default sink needs, such as a transport\.

```csharp
internal sealed class CatSagaSinkCheck
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSagaSinkCheck

| Constructors | |
| :--- | :--- |
| [CatSagaSinkCheck\(IServiceCollection\)](CatSagaSinkCheck..ctor.1J1HGH7FXN8OE3FT8CBEZIBZ4.md 'Cat\.Sagas\.CatSagaSinkCheck\.CatSagaSinkCheck\(Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)') | |

| Fields | |
| :--- | :--- |
| [\_services](CatSagaSinkCheck._services.md 'Cat\.Sagas\.CatSagaSinkCheck\.\_services') | |

| Methods | |
| :--- | :--- |
| [StoresUntilSave\(IServiceProvider\)](CatSagaSinkCheck.StoresUntilSave.TKM6K6LOSNZISQNNCFPXTGFV5.md 'Cat\.Sagas\.CatSagaSinkCheck\.StoresUntilSave\(System\.IServiceProvider\)') | Reads the registration that wins, at the time of the call, so the order of the registrations does not matter\. |
