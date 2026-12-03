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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SQL.CDC](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Sql\.Cdc\.Messaging Assembly](index.md 'index')

## Cat\.Sql\.Cdc\.Messaging Namespace

Sends the changes of the SQL Server change data capture module as event messages through Cat\.Messaging\.

| Classes | |
| :--- | :--- |
| [CatCdcChangeMessage](CatCdcChangeMessage.md 'Cat\.Sql\.Cdc\.Messaging\.CatCdcChangeMessage') | The message a table gets when it is added without a mapping\. It carries the change as column dictionaries\. Every table without a mapping, in every service, sends it to the one topic `cat-sql-cdc-change`\. Map the table to a message of your own to get a typed message and a topic of its own\. |
| [CatMessagingChangeSink](CatMessagingChangeSink.md 'Cat\.Sql\.Cdc\.Messaging\.CatMessagingChangeSink') | Sends the changes as event messages through [ICatDirectMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatDirectMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatDirectMessageSender')\. The message id is always the id of the change, so the bus can drop a repeat\. It sends straight to the transport and never through the outbox, also when the outbox is on\. The change table and the position of the reader already do the work of an outbox: a failed send is read again with the same message id\. It is safe to call for several tables at the same time\. |
| [CatSqlCdcMessagingOptions](CatSqlCdcMessagingOptions.md 'Cat\.Sql\.Cdc\.Messaging\.CatSqlCdcMessagingOptions') | The options of the sink of `AddCatSqlCdcMessaging`\. |

| Enums | |
| :--- | :--- |
| [CatCdcMessageToken](CatCdcMessageToken.md 'Cat\.Sql\.Cdc\.Messaging\.CatCdcMessageToken') | Which token the messages of the sink carry\. |
