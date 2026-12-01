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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.OUTBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Outbox\.Abstractions Assembly](index.md 'index') >> [Cat\.Outbox\.Abstractions Namespace](Cat.Outbox.Abstractions.md 'Cat\.Outbox\.Abstractions') >> [ICatOutboxStore Interface](ICatOutboxStore.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore')

## ICatOutboxStore\.RecordFailedAttemptAsync\(Guid, string, DateTimeOffset, CancellationToken\) Method

Records a failed try that is tried again later\. It adds one to the attempt count, keeps the error and sets the time of the next try\.
It saves at once\.

```csharp
System.Threading.Tasks.Task RecordFailedAttemptAsync(System.Guid id, string error, System.DateTimeOffset nextAttemptAt, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Outbox.Abstractions.ICatOutboxStore.RecordFailedAttemptAsync(System.Guid,string,System.DateTimeOffset,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The [Id](CatOutboxItem.Id.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem\.Id') of the message\.

<a name='Cat.Outbox.Abstractions.ICatOutboxStore.RecordFailedAttemptAsync(System.Guid,string,System.DateTimeOffset,System.Threading.CancellationToken).error'></a>

`error` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type and the message of the error\. The store cuts it at [LastErrorMaxLength](CatOutboxFailedItem.LastErrorMaxLength.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem\.LastErrorMaxLength') characters\.

<a name='Cat.Outbox.Abstractions.ICatOutboxStore.RecordFailedAttemptAsync(System.Guid,string,System.DateTimeOffset,System.Threading.CancellationToken).nextAttemptAt'></a>

`nextAttemptAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The earliest time of the next try\.

<a name='Cat.Outbox.Abstractions.ICatOutboxStore.RecordFailedAttemptAsync(System.Guid,string,System.DateTimeOffset,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that completes when the change is saved\.