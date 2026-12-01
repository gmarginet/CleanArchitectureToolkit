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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.UNITTESTING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.UnitTesting\.Messaging Assembly](index.md 'index')

## Cat\.UnitTesting\.Messaging Namespace

A message sender for unit tests\. It records the messages that were published or sent, and when they were scheduled\.

| Classes | |
| :--- | :--- |
| [FakeMessageSender](FakeMessageSender.md 'Cat\.UnitTesting\.Messaging\.FakeMessageSender') | A message sender for unit tests\. It records the events that were published and the commands that were sent, in one list and in order\. It sends nothing\. It stands in for [ICatMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatMessageSender') and for [ICatSystemMessageSender](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/ICatSystemMessageSender.md 'Cat\.Messaging\.Abstractions\.ICatSystemMessageSender'), and [AsSystem](SentMessage.AsSystem.md 'Cat\.UnitTesting\.Messaging\.SentMessage\.AsSystem') tells which one was used\. It runs the same checks as the real sender, see [CatMessageChecks](../../../Cat.Messaging/namespaces/Cat.Messaging/CatMessageChecks.md 'Cat\.Messaging\.CatMessageChecks'), so a test fails for the same reasons as production\. |
| [SentMessage](SentMessage.md 'Cat\.UnitTesting\.Messaging\.SentMessage') | One message that the [FakeMessageSender](FakeMessageSender.md 'Cat\.UnitTesting\.Messaging\.FakeMessageSender') got\. |
