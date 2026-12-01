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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.EVENTPROCESSOR](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.EventProcessor\.AzureServiceBus Assembly](index.md 'index') >> [Cat\.EventProcessor\.AzureServiceBus Namespace](Cat.EventProcessor.AzureServiceBus.md 'Cat\.EventProcessor\.AzureServiceBus') >> [ServiceBusListener Class](ServiceBusListener.md 'Cat\.EventProcessor\.AzureServiceBus\.ServiceBusListener')

## ServiceBusListener\.HandleAsync\(CatReceiveRegistration, ServiceBusReceivedMessage, Func\<ServiceBusReceivedMessage,CancellationToken,Task\>, Func\<ServiceBusReceivedMessage,IDictionary\<string,object\>,CancellationToken,Task\>, Func\<ServiceBusReceivedMessage,string,string,CancellationToken,Task\>\) Method

Handles one message and settles it\. The settle calls get no token, because the SDK cancels its own token when the stop starts,
and a message that is done must still be completed\.

```csharp
internal System.Threading.Tasks.Task HandleAsync(Cat.EventProcessor.Abstractions.CatReceiveRegistration registration, ServiceBusReceivedMessage received, System.Func<ServiceBusReceivedMessage,System.Threading.CancellationToken,System.Threading.Tasks.Task> complete, System.Func<ServiceBusReceivedMessage,System.Collections.Generic.IDictionary<string,object>?,System.Threading.CancellationToken,System.Threading.Tasks.Task> abandon, System.Func<ServiceBusReceivedMessage,string,string,System.Threading.CancellationToken,System.Threading.Tasks.Task> deadLetter);
```
#### Parameters

<a name='Cat.EventProcessor.AzureServiceBus.ServiceBusListener.HandleAsync(Cat.EventProcessor.Abstractions.CatReceiveRegistration,ServiceBusReceivedMessage,System.Func_ServiceBusReceivedMessage,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,System.Collections.Generic.IDictionary_string,object_,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,string,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_).registration'></a>

`registration` [CatReceiveRegistration](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveRegistration.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveRegistration')

The declared message type\.

<a name='Cat.EventProcessor.AzureServiceBus.ServiceBusListener.HandleAsync(Cat.EventProcessor.Abstractions.CatReceiveRegistration,ServiceBusReceivedMessage,System.Func_ServiceBusReceivedMessage,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,System.Collections.Generic.IDictionary_string,object_,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,string,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_).received'></a>

`received` [Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.servicebusreceivedmessage 'Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage')

The message of the bus\.

<a name='Cat.EventProcessor.AzureServiceBus.ServiceBusListener.HandleAsync(Cat.EventProcessor.Abstractions.CatReceiveRegistration,ServiceBusReceivedMessage,System.Func_ServiceBusReceivedMessage,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,System.Collections.Generic.IDictionary_string,object_,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,string,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_).complete'></a>

`complete` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.servicebusreceivedmessage 'Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Completes the message\.

<a name='Cat.EventProcessor.AzureServiceBus.ServiceBusListener.HandleAsync(Cat.EventProcessor.Abstractions.CatReceiveRegistration,ServiceBusReceivedMessage,System.Func_ServiceBusReceivedMessage,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,System.Collections.Generic.IDictionary_string,object_,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,string,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_).abandon'></a>

`abandon` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.servicebusreceivedmessage 'Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[System\.Collections\.Generic\.IDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.idictionary-2 'System\.Collections\.Generic\.IDictionary\`2')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')

Abandons the message, with the properties to add to it\.

<a name='Cat.EventProcessor.AzureServiceBus.ServiceBusListener.HandleAsync(Cat.EventProcessor.Abstractions.CatReceiveRegistration,ServiceBusReceivedMessage,System.Func_ServiceBusReceivedMessage,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,System.Collections.Generic.IDictionary_string,object_,System.Threading.CancellationToken,System.Threading.Tasks.Task_,System.Func_ServiceBusReceivedMessage,string,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_).deadLetter'></a>

`deadLetter` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-5 'System\.Func\`5')[Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage](https://learn.microsoft.com/en-us/dotnet/api/azure.messaging.servicebus.servicebusreceivedmessage 'Azure\.Messaging\.ServiceBus\.ServiceBusReceivedMessage')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-5 'System\.Func\`5')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-5 'System\.Func\`5')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-5 'System\.Func\`5')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-5 'System\.Func\`5')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-5 'System\.Func\`5')

Moves the message to the dead letter queue, with a reason and a description\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')