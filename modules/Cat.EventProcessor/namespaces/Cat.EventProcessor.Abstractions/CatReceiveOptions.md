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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.EVENTPROCESSOR](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.EventProcessor\.Abstractions Assembly](index.md 'index') >> [Cat\.EventProcessor\.Abstractions Namespace](Cat.EventProcessor.Abstractions.md 'Cat\.EventProcessor\.Abstractions')

## CatReceiveOptions Class

The settings of one declared message type\. Set them in code, and the configuration of the service can change them\.

```csharp
public class CatReceiveOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatReceiveOptions

| Properties | |
| :--- | :--- |
| [AllowAnonymous](CatReceiveOptions.AllowAnonymous.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.AllowAnonymous') | Keeps this message type open on purpose\. It runs even when the service denies message types without a policy\. A token that the message carries is still validated\. A named policy or a rule still applies, so this setting never lets a message past them\. The default is false\. |
| [AuthorizationRules](CatReceiveOptions.AuthorizationRules.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.AuthorizationRules') | Rules that a developer states in code next to the message type, instead of a named policy\. The project that implements [ICatMessageAuthorizer](ICatMessageAuthorizer.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageAuthorizer') adds extension methods to fill this list, so this project stays free of ASP\.NET Core\. A message must pass the named policy and every rule\. |
| [ConfigurationName](CatReceiveOptions.ConfigurationName.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.ConfigurationName') | The name of the message type in the configuration, the development endpoint and the logs\. Null means the class name\. Set it in code when two message types the service receives have the same class name in two namespaces, such as `PaymentStatusChanged`, because they would share one configuration section\. The start stops when such a clash has no name\. |
| [FailureOverrides](CatReceiveOptions.FailureOverrides.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.FailureOverrides') | Overrides the failure table for this message type\. The key is the name of the response type, such as `NotFound` or `InternalServerError`, in any casing\. The value is what to do with the message\. The listener logs a warning at startup for a key that names no failure type of the toolkit, because it is ignored unless it names a failure type of your own\. |
| [HasAuthorizationRule](CatReceiveOptions.HasAuthorizationRule.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.HasAuthorizationRule') | True when the message type has a named policy or a rule\. |
| [MaxConcurrentCalls](CatReceiveOptions.MaxConcurrentCalls.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.MaxConcurrentCalls') | How many messages of this type are handled at the same time\. Null means the default of the bus\. |
| [Policy](CatReceiveOptions.Policy.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.Policy') | The name of the authorization policy that a message of this type must pass before the handler runs\. Null means no named policy\. The policy is one of ASP\.NET Core, defined in the service\. It needs an [ICatMessageAuthorizer](ICatMessageAuthorizer.md 'Cat\.EventProcessor\.Abstractions\.ICatMessageAuthorizer') in the service, such as the one of `Cat.EventProcessor.Authorization`\. |
| [UseInbox](CatReceiveOptions.UseInbox.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.UseInbox') | Switches the inbox on for this message type\. The receiver then skips a message that was handled before\. It needs the inbox store of `Cat.Inbox` in the service, such as the one of `AddCatInboxEfCore`, or an [ICatHandledMessages](ICatHandledMessages.md 'Cat\.EventProcessor\.Abstractions\.ICatHandledMessages') of your own\. The default is false, so a message type has no inbox unless you ask for it\. |
