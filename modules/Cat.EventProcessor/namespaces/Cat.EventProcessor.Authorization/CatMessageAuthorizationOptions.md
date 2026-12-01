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
  
##### >> [Cat\.EventProcessor\.Authorization Assembly](index.md 'index') >> [Cat\.EventProcessor\.Authorization Namespace](Cat.EventProcessor.Authorization.md 'Cat\.EventProcessor\.Authorization')

## CatMessageAuthorizationOptions Class

The settings of the authorization of messages\.

```csharp
public class CatMessageAuthorizationOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatMessageAuthorizationOptions

| Properties | |
| :--- | :--- |
| [AuthenticationScheme](CatMessageAuthorizationOptions.AuthenticationScheme.md 'Cat\.EventProcessor\.Authorization\.CatMessageAuthorizationOptions\.AuthenticationScheme') | The JWT bearer scheme whose options validate the token of a message\. The default is `Bearer`\. The service registers that scheme, also when it has no HTTP authentication\. The start stops when its options have no authority, no metadata address, no configuration and no signing key, because every token would fail\. |
| [DenyMessagesWithoutPolicy](CatMessageAuthorizationOptions.DenyMessagesWithoutPolicy.md 'Cat\.EventProcessor\.Authorization\.CatMessageAuthorizationOptions\.DenyMessagesWithoutPolicy') | When true, the receiver denies a message type that has no policy and no rule\. The default is false, so a service keeps working while its message types get their rules\. The listener logs the message types without a rule at startup either way\. A message type that is open on purpose sets [AllowAnonymous](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveOptions.AllowAnonymous.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.AllowAnonymous')\. |
| [ExpiredTokenGrace](CatMessageAuthorizationOptions.ExpiredTokenGrace.md 'Cat\.EventProcessor\.Authorization\.CatMessageAuthorizationOptions\.ExpiredTokenGrace') | How long after its expiry the token of a message that is not scheduled is still accepted\. The default is 1 hour\. The outbox sends a message after the commit, and after an outage it can send a message whose token expired in between\. Within the grace such a message is handled, after it a message is dead lettered as `Unauthorized`\. The roles come from the token, so a role that was taken away still works in a message for up to the grace\. Set it to [System\.TimeSpan\.Zero](https://learn.microsoft.com/en-us/dotnet/api/system.timespan.zero 'System\.TimeSpan\.Zero') to check the lifetime strictly\. |
| [MaxScheduleDelay](CatMessageAuthorizationOptions.MaxScheduleDelay.md 'Cat\.EventProcessor\.Authorization\.CatMessageAuthorizationOptions\.MaxScheduleDelay') | How long after its expiry the token of a scheduled message is still accepted\. The default is 7 days\. The token of a scheduled message is made when it is sent and has expired when the bus delivers it, so its lifetime is checked against this limit, counted from the arrival of the message\. A copy of an old token, scheduled again by someone with the send right, is refused once it is older than the limit\. Keep the timeout of a saga below it, because the timeout is a scheduled message\. |
