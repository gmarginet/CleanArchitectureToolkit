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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.MESSAGING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Messaging Assembly](index.md 'index') >> [Cat\.Messaging Namespace](Cat.Messaging.md 'Cat\.Messaging')

## CatOutgoingMessageFactory Class

Builds the [CatOutgoingMessage](../../../Cat.Messaging/namespaces/Cat.Messaging.Abstractions/CatOutgoingMessage.md 'Cat\.Messaging\.Abstractions\.CatOutgoingMessage') of a message, without the token\. Every sender uses it, so they all write the same message\.

```csharp
internal static class CatOutgoingMessageFactory
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutgoingMessageFactory

| Methods | |
| :--- | :--- |
| [Create\(ICatMessage, CatMessageKind, Nullable&lt;DateTimeOffset&gt;, ICatMessageNameResolver, ICatMessageSerializer\)](CatOutgoingMessageFactory.Create.RTKSJ1HOQIPUZC4W8IUU72BD7.md 'Cat\.Messaging\.CatOutgoingMessageFactory\.Create\(Cat\.Messaging\.Abstractions\.ICatMessage, Cat\.Messaging\.Abstractions\.CatMessageKind, System\.Nullable\<System\.DateTimeOffset\>, Cat\.Messaging\.Abstractions\.ICatMessageNameResolver, Cat\.Messaging\.ICatMessageSerializer\)') | Checks the message and builds what goes to the bus: the name, the body, the ids and both cultures of the sender\. |
| [SetToken\(CatOutgoingMessage, string\)](CatOutgoingMessageFactory.SetToken.AHGOPIMKZM8SL2GVOHYWG9S3B.md 'Cat\.Messaging\.CatOutgoingMessageFactory\.SetToken\(Cat\.Messaging\.Abstractions\.CatOutgoingMessage, string\)') | Puts the token in the `Authorization` property\. |
