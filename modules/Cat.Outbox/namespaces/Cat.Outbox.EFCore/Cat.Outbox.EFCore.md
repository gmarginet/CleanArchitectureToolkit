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
  
##### >> [Cat\.Outbox\.EFCore Assembly](index.md 'index')

## Cat\.Outbox\.EFCore Namespace

The outbox table for EF Core\. A message is added to the same `DbContext` as the entities,
so one `SaveChanges` saves both\.

| Classes | |
| :--- | :--- |
| [CatOutboxLease](CatOutboxLease.md 'Cat\.Outbox\.EFCore\.CatOutboxLease') | The lease of the outbox sender, as one row of the table `CatOutboxLease`\. Only the instance that holds the lease sends, so in normal work several instances of a service do not send the same row\. A row can still go twice after a crash, or when one send takes longer than the lease, so the receiver handles a message more than once\. |
| [CatOutboxMessage](CatOutboxMessage.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage') | One row of the outbox table\. |
| [EfCoreOutboxStore&lt;TDbContext&gt;](EfCoreOutboxStore_TDbContext_.md 'Cat\.Outbox\.EFCore\.EfCoreOutboxStore\<TDbContext\>') | [ICatOutboxStore](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/ICatOutboxStore.md 'Cat\.Outbox\.Abstractions\.ICatOutboxStore') on a `DbContext` of the service\. |
| [ModelBuilderExtensions](ModelBuilderExtensions.md 'Cat\.Outbox\.EFCore\.ModelBuilderExtensions') | Adds the outbox tables to the model of a `DbContext`\. |
| [OutboxCreatedAt](OutboxCreatedAt.md 'Cat\.Outbox\.EFCore\.OutboxCreatedAt') | Hands out the [CreatedAt](CatOutboxMessage.CreatedAt.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.CreatedAt') of new outbox rows, always later than the one before in this process\. The sender sends the rows of one entity and session in the order of that time\. Two rows that one request adds right after each other could otherwise get the same time, and then their order would be left to chance\. |
