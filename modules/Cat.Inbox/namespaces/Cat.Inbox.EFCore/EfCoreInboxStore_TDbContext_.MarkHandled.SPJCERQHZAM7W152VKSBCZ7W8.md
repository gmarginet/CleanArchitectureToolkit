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

## EfCoreInboxStore\<TDbContext\>\.MarkHandled\(string\) Method

Changes the row that this scope claimed or took over to handled\. It does not save\. Inside an open [CatInboxHandling](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxHandling.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling'),
a store that supports it hands the mark to the first save of the work, in any scope\. Otherwise the next `SaveChanges` on the context
of this scope commits it\. The mark only lands on a row that still carries the token of the claim, so a save after another copy took
the claim over fails\.

```csharp
public void MarkHandled(string messageId);
```
#### Parameters

<a name='Cat.Inbox.EFCore.EfCoreInboxStore_TDbContext_.MarkHandled(string).messageId'></a>

`messageId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The ID of the message\.

Implements [MarkHandled\(string\)](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.MarkHandled.1TAJJNQLPC29L0L1I0B66DF72.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore\.MarkHandled\(System\.String\)')