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
  
##### >> [Cat\.Inbox\.AspNetCore Assembly](index.md 'index') >> [Cat\.Inbox\.AspNetCore\.Extensions Namespace](Cat.Inbox.AspNetCore.Extensions.md 'Cat\.Inbox\.AspNetCore\.Extensions') >> [EndpointConventionBuilderExtensions Class](EndpointConventionBuilderExtensions.md 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions')

## EndpointConventionBuilderExtensions\.WithCatInbox Method

| Overloads | |
| :--- | :--- |
| [WithCatInbox&lt;TBuilder,TArgument&gt;\(this TBuilder, Func&lt;TArgument,string&gt;, int, Nullable&lt;TimeSpan&gt;\)](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_) 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder,TArgument\>\(this TBuilder, System\.Func\<TArgument,string\>, int, System\.Nullable\<System\.TimeSpan\>\)') | Skips a call whose id was handled before\. The id comes from an argument the endpoint already bound, such as the body\. |
| [WithCatInbox&lt;TBuilder&gt;\(this TBuilder, string, int, Nullable&lt;TimeSpan&gt;\)](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_) 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder\>\(this TBuilder, string, int, System\.Nullable\<System\.TimeSpan\>\)') | Skips a call whose id was handled before\. The id is the value of a header, such as `webhook-id`\. |

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_)'></a>

## EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder,TArgument\>\(this TBuilder, Func\<TArgument,string\>, int, Nullable\<TimeSpan\>\) Method

Skips a call whose id was handled before\. The id comes from an argument the endpoint already bound, such as the body\.

```csharp
public static TBuilder WithCatInbox<TBuilder,TArgument>(this TBuilder builder, System.Func<TArgument,string?> idSelector, int repeatStatusCode=200, System.Nullable<System.TimeSpan> claimDuration=null)
    where TBuilder : Microsoft.AspNetCore.Builder.IEndpointConventionBuilder;
```
#### Type parameters

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).TBuilder'></a>

`TBuilder`

The type of the endpoint builder\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).TArgument'></a>

`TArgument`

The type of the bound argument that holds the id\.
#### Parameters

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).builder'></a>

`builder` [TBuilder](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).TBuilder 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder,TArgument\>\(this TBuilder, System\.Func\<TArgument,string\>, int, System\.Nullable\<System\.TimeSpan\>\)\.TBuilder')

The endpoint builder\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).idSelector'></a>

`idSelector` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TArgument](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).TArgument 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder,TArgument\>\(this TBuilder, System\.Func\<TArgument,string\>, int, System\.Nullable\<System\.TimeSpan\>\)\.TArgument')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Reads the id from the argument\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).repeatStatusCode'></a>

`repeatStatusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The status that a repeated call gets\. The body is empty\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).claimDuration'></a>

`claimDuration` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long a claim lasts\. After a crash, a repeat takes the claim over once it ran out\.
            Set it longer than the slowest work of the endpoint\. Null means 5 minutes\.

#### Returns
[TBuilder](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder,TArgument_(thisTBuilder,System.Func_TArgument,string_,int,System.Nullable_System.TimeSpan_).TBuilder 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder,TArgument\>\(this TBuilder, System\.Func\<TArgument,string\>, int, System\.Nullable\<System\.TimeSpan\>\)\.TBuilder')  
The same builder, so calls can be chained\.

### Remarks
Use it for a provider that sends the id in the body\. The filter finds the argument by its type, so the endpoint
must have exactly one argument of that type\. See the overload with a header for the rest of the rules\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_)'></a>

## EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder\>\(this TBuilder, string, int, Nullable\<TimeSpan\>\) Method

Skips a call whose id was handled before\. The id is the value of a header, such as `webhook-id`\.

```csharp
public static TBuilder WithCatInbox<TBuilder>(this TBuilder builder, string header, int repeatStatusCode=200, System.Nullable<System.TimeSpan> claimDuration=null)
    where TBuilder : Microsoft.AspNetCore.Builder.IEndpointConventionBuilder;
```
#### Type parameters

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_).TBuilder'></a>

`TBuilder`

The type of the endpoint builder\.
#### Parameters

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_).builder'></a>

`builder` [TBuilder](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_).TBuilder 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder\>\(this TBuilder, string, int, System\.Nullable\<System\.TimeSpan\>\)\.TBuilder')

The endpoint builder\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_).header'></a>

`header` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the header with the id of the call\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_).repeatStatusCode'></a>

`repeatStatusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The status that a repeated call gets\. The body is empty\.

<a name='Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_).claimDuration'></a>

`claimDuration` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long a claim lasts\. After a crash, a repeat takes the claim over once it ran out\.
            Set it longer than the slowest work of the endpoint\. Null means 5 minutes\.

#### Returns
[TBuilder](EndpointConventionBuilderExtensions.WithCatInbox.md#Cat.Inbox.AspNetCore.Extensions.EndpointConventionBuilderExtensions.WithCatInbox_TBuilder_(thisTBuilder,string,int,System.Nullable_System.TimeSpan_).TBuilder 'Cat\.Inbox\.AspNetCore\.Extensions\.EndpointConventionBuilderExtensions\.WithCatInbox\<TBuilder\>\(this TBuilder, string, int, System\.Nullable\<System\.TimeSpan\>\)\.TBuilder')  
The same builder, so calls can be chained\.

### Remarks
The filter claims the call in the inbox, in a save of its own, before the endpoint runs\. The key of the row is the route and the id,
such as `POST /webhooks/refund|evt_123`\. A copy that comes while the claim runs gets `409 Conflict`\.
The mark of the claim rides on the `SaveChanges` of the endpoint, and the filter saves it when the endpoint saved nothing\.
A call that fails releases the claim, so the provider can send it again\. A call without the header is handled without the inbox,
and the filter logs a warning\. Check the signature of a webhook before this filter, with the SDK of the provider\.