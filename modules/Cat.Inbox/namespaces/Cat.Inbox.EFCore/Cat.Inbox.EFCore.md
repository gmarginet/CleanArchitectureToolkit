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
  
##### >> [Cat\.Inbox\.EFCore Assembly](index.md 'index')

## Cat\.Inbox\.EFCore Namespace

The optional inbox for EF Core, for handlers that cannot be idempotent\.
It stores the ID of a handled message in the same `SaveChanges` as the work of the handler, so a repeated message is skipped\.

| Classes | |
| :--- | :--- |
| [CatInboxInterceptor&lt;TDbContext&gt;](CatInboxInterceptor_TDbContext_.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>') | Adds the pending mark of the inbox to the first save of the work, in any scope of the handling, so the work and the mark commit together\. It also follows the transaction of that save, so a mark inside a transaction only counts as saved after the commit\. |
| [CatInboxInterceptor&lt;TDbContext&gt;\.HeldBackRow](CatInboxInterceptor_TDbContext_.HeldBackRow.md 'Cat\.Inbox\.EFCore\.CatInboxInterceptor\<TDbContext\>\.HeldBackRow') | |
| [CatInboxMessage](CatInboxMessage.md 'Cat\.Inbox\.EFCore\.CatInboxMessage') | One row of the inbox table: a message that the service handled, or that a copy claimed and is handling right now\. |
| [EfCoreInboxStore&lt;TDbContext&gt;](EfCoreInboxStore_TDbContext_.md 'Cat\.Inbox\.EFCore\.EfCoreInboxStore\<TDbContext\>') | [ICatInboxStore](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/ICatInboxStore.md 'Cat\.Inbox\.Abstractions\.ICatInboxStore') on a `DbContext` of the service\. |
| [InboxPendingMark](InboxPendingMark.md 'Cat\.Inbox\.EFCore\.InboxPendingMark') | The mark of one handling that is not saved yet\. The EF Core store puts it in the open [CatInboxHandling](../../../Cat.Inbox/namespaces/Cat.Inbox.Abstractions/CatInboxHandling.md 'Cat\.Inbox\.Abstractions\.CatInboxHandling'), and the interceptor adds it to the first save of the work\. Every change goes through a lock, because a handler can run work in parallel\. |
| [ModelBuilderExtensions](ModelBuilderExtensions.md 'Cat\.Inbox\.EFCore\.ModelBuilderExtensions') | Adds the inbox table to the model of a `DbContext`\. |

| Enums | |
| :--- | :--- |
| [InboxMarkState](InboxMarkState.md 'Cat\.Inbox\.EFCore\.InboxMarkState') | What a pending mark is doing\. |
