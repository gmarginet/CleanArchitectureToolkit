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
  
##### >> [Cat\.Inbox\.AspNetCore Assembly](index.md 'index') >> [Cat\.Inbox\.AspNetCore\.Extensions Namespace](Cat.Inbox.AspNetCore.Extensions.md 'Cat\.Inbox\.AspNetCore\.Extensions')

## EndpointConventionBuilderExtensions Class

Adds the inbox to an endpoint, so a call that was handled before is skipped\.

```csharp
public static class EndpointConventionBuilderExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → EndpointConventionBuilderExtensions

| Methods | |
| :--- | :--- |
| [ClaimDurationOf\(Nullable&lt;TimeSpan&gt;\)](EndpointConventionBuilderExtensions.ClaimDurationOf.2JLJRI0QKI9J9A2G702RB6SF5.md 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.ClaimDurationOf\(System\.Nullable\<System\.TimeSpan\>\)') | |
| [WithCatInbox&lt;TBuilder,TArgument&gt;\(this TBuilder, Func&lt;TArgument,string&gt;, int, Nullable&lt;TimeSpan&gt;\)](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_) 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder,TArgument\>\(this TBuilder, System\.Func\<TArgument,string\>, int, System\.Nullable\<System\.TimeSpan\>\)') | Skips a call whose id was handled before\. The id comes from an argument the endpoint already bound, such as the body\. |
| [WithCatInbox&lt;TBuilder&gt;\(this TBuilder, string, int, Nullable&lt;TimeSpan&gt;\)](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_) 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder\>\(this TBuilder, string, int, System\.Nullable\<System\.TimeSpan\>\)') | Skips a call whose id was handled before\. The id is the value of a header, such as `webhook-id`\. |
