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
  
##### >> [Cat\.Sql\.Cdc\.Messaging Assembly](index.md 'index') >> [Cat\.Sql\.Cdc\.Messaging\.Extensions Namespace](Cat.Sql.Cdc.Messaging.Extensions.md 'Cat\.Sql\.Cdc\.Messaging\.Extensions')

## ServiceCollectionExtensions Class

Registration helpers for the bridge between the change data capture module and `Cat.Messaging`\.

```csharp
public static class ServiceCollectionExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ServiceCollectionExtensions

| Methods | |
| :--- | :--- |
| [AddCatSqlCdcMessaging\(this IServiceCollection, Action&lt;CatSqlCdcMessagingOptions&gt;\)](ServiceCollectionExtensions.AddCatSqlCdcMessaging.4IST48KB5RPVUMHQLNP3D33M7.md 'Cat\.Sql\.Cdc\.Messaging\.Extensions\.ServiceCollectionExtensions\.AddCatSqlCdcMessaging\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection, System\.Action\<Cat\.Sql\.Cdc\.Messaging\.CatSqlCdcMessagingOptions\>\)') | Registers the sink that sends every change as an event message through `ICatDirectMessageSender`\. It sends straight to the transport and never through the outbox, also when `Cat.Outbox` is on\. Register `Cat.Messaging` as well\. |
