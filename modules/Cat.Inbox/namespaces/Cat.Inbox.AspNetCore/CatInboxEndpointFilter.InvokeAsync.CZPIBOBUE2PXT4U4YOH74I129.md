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
  
##### >> [Cat\.Inbox\.AspNetCore Assembly](index.md 'index') >> [Cat\.Inbox\.AspNetCore Namespace](Cat.Inbox.AspNetCore.md 'Cat\.Inbox\.AspNetCore') >> [CatInboxEndpointFilter Class](CatInboxEndpointFilter.md 'Cat\.Inbox\.AspNetCore\.CatInboxEndpointFilter')

## CatInboxEndpointFilter\.InvokeAsync\(EndpointFilterInvocationContext, EndpointFilterDelegate, Func\<EndpointFilterInvocationContext,string\>, string, int, TimeSpan\) Method

Claims the call in the inbox before the endpoint runs\. A call that was handled before gets the repeat status, and a call that another
copy handles right now gets `409 Conflict`\. After a success the mark of the claim is saved with the work, also in a scope of its own,
or by the filter when no save of the work carried it\. After a failure the claim is released, so a retry of the provider runs the endpoint again\.

```csharp
internal static System.Threading.Tasks.ValueTask<object?> InvokeAsync(Microsoft.AspNetCore.Http.EndpointFilterInvocationContext context, Microsoft.AspNetCore.Http.EndpointFilterDelegate next, System.Func<Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,string?> readId, string idSource, int repeatStatusCode, System.TimeSpan claimDuration);
```
#### Parameters

<a name='Cat.Inbox.AspNetCore.CatInboxEndpointFilter.InvokeAsync(Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,Microsoft.AspNetCore.Http.EndpointFilterDelegate,System.Func_Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,string_,string,int,System.TimeSpan).context'></a>

`context` [Microsoft\.AspNetCore\.Http\.EndpointFilterInvocationContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.endpointfilterinvocationcontext 'Microsoft\.AspNetCore\.Http\.EndpointFilterInvocationContext')

<a name='Cat.Inbox.AspNetCore.CatInboxEndpointFilter.InvokeAsync(Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,Microsoft.AspNetCore.Http.EndpointFilterDelegate,System.Func_Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,string_,string,int,System.TimeSpan).next'></a>

`next` [Microsoft\.AspNetCore\.Http\.EndpointFilterDelegate](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.endpointfilterdelegate 'Microsoft\.AspNetCore\.Http\.EndpointFilterDelegate')

<a name='Cat.Inbox.AspNetCore.CatInboxEndpointFilter.InvokeAsync(Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,Microsoft.AspNetCore.Http.EndpointFilterDelegate,System.Func_Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,string_,string,int,System.TimeSpan).readId'></a>

`readId` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[Microsoft\.AspNetCore\.Http\.EndpointFilterInvocationContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.endpointfilterinvocationcontext 'Microsoft\.AspNetCore\.Http\.EndpointFilterInvocationContext')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

<a name='Cat.Inbox.AspNetCore.CatInboxEndpointFilter.InvokeAsync(Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,Microsoft.AspNetCore.Http.EndpointFilterDelegate,System.Func_Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,string_,string,int,System.TimeSpan).idSource'></a>

`idSource` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.Inbox.AspNetCore.CatInboxEndpointFilter.InvokeAsync(Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,Microsoft.AspNetCore.Http.EndpointFilterDelegate,System.Func_Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,string_,string,int,System.TimeSpan).repeatStatusCode'></a>

`repeatStatusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='Cat.Inbox.AspNetCore.CatInboxEndpointFilter.InvokeAsync(Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,Microsoft.AspNetCore.Http.EndpointFilterDelegate,System.Func_Microsoft.AspNetCore.Http.EndpointFilterInvocationContext,string_,string,int,System.TimeSpan).claimDuration'></a>

`claimDuration` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

#### Returns
[System\.Threading\.Tasks\.ValueTask&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1 'System\.Threading\.Tasks\.ValueTask\`1')[System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask-1 'System\.Threading\.Tasks\.ValueTask\`1')