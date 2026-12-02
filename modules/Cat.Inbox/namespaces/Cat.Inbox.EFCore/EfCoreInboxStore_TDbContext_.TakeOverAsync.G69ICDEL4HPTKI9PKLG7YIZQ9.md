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

## EfCoreInboxStore\<TDbContext\>\.TakeOverAsync\(string, string, Nullable\<TimeSpan\>, CatInboxTakeOverRule, CancellationToken\) Method

Takes over the claim of a row that [ClaimAsync\(string, string, string, Nullable&lt;TimeSpan&gt;, CancellationToken\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.ClaimAsync.HJZDSESP68Y387N30KLHMVUE6.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.ClaimAsync\(System\.String,System\.String,System\.String,System\.Nullable\{System\.TimeSpan\},System\.Threading\.CancellationToken\)') could not claim, in one update, so only one copy gets it\.
A row that a failed handling released is taken first\. The row stays tracked afterwards, as after a claim\.

```csharp
public System.Threading.Tasks.Task<Cat.Inbox.Abstractions.CatInboxTakeOverResult> TakeOverAsync(string messageId, string holder, System.Nullable<System.TimeSpan> claimDuration, Cat.Inbox.Abstractions.CatInboxTakeOverRule rule, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.TakeOverAsync(string,string,System.Nullable_System.TimeSpan_,Cat.Inbox.Abstractions.CatInboxTakeOverRule,System.Threading.CancellationToken).messageId'></a>

`messageId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The ID of the message\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.TakeOverAsync(string,string,System.Nullable_System.TimeSpan_,Cat.Inbox.Abstractions.CatInboxTakeOverRule,System.Threading.CancellationToken).holder'></a>

`holder` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of this copy\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.TakeOverAsync(string,string,System.Nullable_System.TimeSpan_,Cat.Inbox.Abstractions.CatInboxTakeOverRule,System.Threading.CancellationToken).claimDuration'></a>

`claimDuration` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long the new claim lasts\. Null for a claim that never runs out by time\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.TakeOverAsync(string,string,System.Nullable_System.TimeSpan_,Cat.Inbox.Abstractions.CatInboxTakeOverRule,System.Threading.CancellationToken).rule'></a>

`rule` [CatInboxTakeOverRule](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxTakeOverRule.md 'Cat\.Inbox\.Abstractions\.CatInboxTakeOverRule')

Which claims may be taken over\.

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.TakeOverAsync(string,string,System.Nullable_System.TimeSpan_,Cat.Inbox.Abstractions.CatInboxTakeOverRule,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

Implements [TakeOverAsync\(string, string, Nullable&lt;TimeSpan&gt;, CatInboxTakeOverRule, CancellationToken\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.TakeOverAsync.S8QFU4HWEOFKK56KU12UNCLJ3.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.TakeOverAsync\(System\.String,System\.String,System\.Nullable\{System\.TimeSpan\},Cat\.Inbox\.Abstractions\.CatInboxTakeOverRule,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[CatInboxTakeOverResult](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxTakeOverResult.md 'Cat\.Inbox\.Abstractions\.CatInboxTakeOverResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What this copy took, or [None](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxTakeOverResult.md#Cat.Inbox.Abstractions.CatInboxTakeOverResult.None 'Cat\.Inbox\.Abstractions\.CatInboxTakeOverResult\.None')\.