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
  
##### >> [Cat\.Outbox\.EFCore Assembly](index.md 'index') >> [Cat\.Outbox\.EFCore Namespace](Cat.Outbox.EFCore.md 'Cat\.Outbox\.EFCore') >> [EfCoreOutboxStore&lt;TDbContext&gt; Class](EfCoreOutboxStore_TDbContext_.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>')

## EfCoreOutboxStore\<TDbContext\>\.TryAcquireLeaseAsync\(string, TimeSpan, CancellationToken\) Method

Takes or renews the lease of the sender\. Only the holder of the lease sends, so in normal work several instances of a service do not send the same row\.
A row can still go twice: after a crash between the send and [MarkSentAsync\(Guid, CancellationToken\)](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.MarkSentAsync.2F803FDL0KU53NXFPHKWHKZT7.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.MarkSentAsync\(System\.Guid,System\.Threading\.CancellationToken\)'), or when one send takes longer than the lease
and another instance takes it over\. The receiver handles that, such as with an inbox\.
The lease is free when nobody holds it or when it ran out\.

```csharp
public System.Threading.Tasks.Task<bool> TryAcquireLeaseAsync(string holder, System.TimeSpan duration, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.TryAcquireLeaseAsync(string,System.TimeSpan,System.Threading.CancellationToken).holder'></a>

`holder` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of this sender\. It is the same for every call of one sender\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.TryAcquireLeaseAsync(string,System.TimeSpan,System.Threading.CancellationToken).duration'></a>

`duration` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

How long the lease lasts from now\.

<a name='Cat.Outbox.EFCore.EfCoreOutboxStore_TDbContext_.TryAcquireLeaseAsync(string,System.TimeSpan,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [TryAcquireLeaseAsync\(string, TimeSpan, CancellationToken\)](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.TryAcquireLeaseAsync.CT717QEJAWXBCT5U7LBT8K477.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore\.TryAcquireLeaseAsync\(System\.String,System\.TimeSpan,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
`true` when this sender holds the lease now, `false` when another sender holds it\.