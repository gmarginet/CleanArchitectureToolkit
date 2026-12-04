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
  
##### >> [Cat\.Inbox\.AspNetCore Assembly](index.md 'index') >> [Cat\.Inbox\.AspNetCore Namespace](Cat.Inbox.AspNetCore.md 'Cat\.Inbox\.AspNetCore')

## CatInboxEndpointFilter Class

The work of the filter that `WithCatInbox` adds to an endpoint\.

```csharp
internal static class CatInboxEndpointFilter
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatInboxEndpointFilter

| Constructors | |
| :--- | :--- |
| [CatInboxEndpointFilter\(\)](CatInboxEndpointFilter.CatInboxEndpointFilter().md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.CatInboxEndpointFilter\(\)') | |

| Fields | |
| :--- | :--- |
| [DefaultClaimDuration](CatInboxEndpointFilter.DefaultClaimDuration.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.DefaultClaimDuration') | How long a claim lasts when the endpoint sets no duration\. |
| [HashPrefix](CatInboxEndpointFilter.HashPrefix.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.HashPrefix') | |
| [InboxKeyMaxLength](CatInboxEndpointFilter.InboxKeyMaxLength.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.InboxKeyMaxLength') | The most characters of an inbox key, as the column of the table holds them\. |
| [MessageTypeMaxLength](CatInboxEndpointFilter.MessageTypeMaxLength.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.MessageTypeMaxLength') | |

| Methods | |
| :--- | :--- |
| [InboxKeyOf\(string, string\)](CatInboxEndpointFilter.InboxKeyOf.SYF8YSP4AEBO1QUCHMTWB9XQ6.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.InboxKeyOf\(string, string\)') | Builds the key of the inbox row: the route, a bar and the id, so two endpoints never share a row\. A key longer than the column becomes `sha256:` and the SHA\-256 of the key in hex\. |
| [InvokeAsync\(EndpointFilterInvocationContext, EndpointFilterDelegate, Func&lt;EndpointFilterInvocationContext,string&gt;, string, int, TimeSpan\)](CatInboxEndpointFilter.InvokeAsync.CZPIBOBUE2PXT4U4YOH74I129.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.InvokeAsync\(Microsoft\.AspNetCore\.Http\.EndpointFilterInvocationContext, Microsoft\.AspNetCore\.Http\.EndpointFilterDelegate, System\.Func\<Microsoft\.AspNetCore\.Http\.EndpointFilterInvocationContext,string\>, string, int, System\.TimeSpan\)') | Claims the call in the inbox before the endpoint runs\. A call that was handled before gets the repeat status, and a call that another copy handles right now gets `409 Conflict`\. After a success the mark of the claim is saved with the work, also in a scope of its own, or by the filter when no save of the work carried it\. After a failure the claim is released, so a retry of the provider runs the endpoint again\. |
| [IsFailure\(object\)](CatInboxEndpointFilter.IsFailure.Z389552NJHX5N5YS9SMJX1MP3.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.IsFailure\(object\)') | |
| [RouteOf\(HttpContext\)](CatInboxEndpointFilter.RouteOf.YJ76A2SDN23T06IAX2015R7X4.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter\.RouteOf\(Microsoft\.AspNetCore\.Http\.HttpContext\)') | |
