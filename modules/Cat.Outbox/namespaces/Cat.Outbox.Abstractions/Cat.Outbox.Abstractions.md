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
  
##### >> [Cat\.Outbox\.Abstractions Assembly](index.md 'index')

## Cat\.Outbox\.Abstractions Namespace

The contract of the outbox store and the item it hands to the sender\.

| Classes | |
| :--- | :--- |
| [CatOutboxFailedItem](CatOutboxFailedItem.md 'Cat\.Outbox\.Abstractions\.CatOutboxFailedItem') | A message that the sender gave up on\. It stays in the outbox until you send it again or delete it\. |
| [CatOutboxItem](CatOutboxItem.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem') | A message that waits in the outbox to be sent\. |
| [CatOutboxRetryingItem](CatOutboxRetryingItem.md 'Cat\.Outbox\.Abstractions\.CatOutboxRetryingItem') | A pending message that failed at least once and that the sender still tries\. While it waits, it holds back the messages behind it with the same key\. |

| Interfaces | |
| :--- | :--- |
| [ICatOutboxStore](ICatOutboxStore.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore') | Stores the messages of the outbox\. `Cat.Outbox.EFCore` has the implementation for EF Core\. A row is pending, sent or failed\. A pending row has no sent time and no failed time\. |

| Enums | |
| :--- | :--- |
| [CatOutboxOrderScope](CatOutboxOrderScope.md 'Cat\.Outbox\.Abstractions\.CatOutboxOrderScope') | Which messages a failing message holds back, so the order of the messages behind it is kept\. |
