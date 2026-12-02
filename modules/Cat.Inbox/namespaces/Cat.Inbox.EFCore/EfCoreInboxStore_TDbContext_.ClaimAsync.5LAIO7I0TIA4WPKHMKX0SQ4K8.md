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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.INBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Inbox\.EFCore Assembly](index.md 'index') >> [Cat\.Inbox\.EFCore Namespace](Cat.Inbox.EFCore.md 'Cat\.Inbox\.EFCore') >> [EfCoreInboxStore&lt;TDbContext&gt; Class](EfCoreInboxStore_TDbContext_.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>')

## EfCoreInboxStore\<TDbContext\>\.ClaimAsync\(string, string, string, Nullable\<TimeSpan\>, CancellationToken\) Method

Claims the message before the work, in a save of its own\. The row is marked as running and stays tracked, so
[MarkHandled\(string\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(System\.String\)') can change it afterwards\.

```csharp
public System.Threading.Tasks.Task<Cat.Inbox.Abstractions.CatInboxClaimResult> ClaimAsync(string messageId, string messageType, string holder, System.Nullable<System.TimeSpan> claimDuration, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.ClaimAsync(string,string,string,System.Nullable_System.TimeSpan_,System.Threading.CancellationToken).messageId'></a>

`messageId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The ID of the message, at most 128 characters\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.ClaimAsync(string,string,string,System.Nullable_System.TimeSpan_,System.Threading.CancellationToken).messageType'></a>

`messageType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the message type\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.ClaimAsync(string,string,string,System.Nullable_System.TimeSpan_,System.Threading.CancellationToken).holder'></a>

`holder` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of this copy\. Only a copy with the same token can release the claim or mark it as handled\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.ClaimAsync(string,string,string,System.Nullable_System.TimeSpan_,System.Threading.CancellationToken).claimDuration'></a>

`claimDuration` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long the claim lasts before another copy may take it over\. Null for a claim that never runs out by time,
            such as one of the receiver, which the bus tells when to take over\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.ClaimAsync(string,string,string,System.Nullable_System.TimeSpan_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.ClaimAsync.HJZDSESP68Y387N30KLHMVUE6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ClaimAsync\(System\.String,System\.String,System\.String,System\.Nullable\{System\.TimeSpan\},System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[CatInboxClaimResult](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxClaimResult.md 'Cat\.Inbox\.Abstractions\.CatInboxClaimResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
Whether this copy claimed the row, or what it found instead\.

### Remarks
A failed insert only counts as lost when the row exists afterwards\. Otherwise the store throws the error of the database,
so a short database error fails the handling and the handling is retried\.
The store throws an [System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException') when the context holds other changes that are not saved,
because the save of the claim would write them before the work runs\.