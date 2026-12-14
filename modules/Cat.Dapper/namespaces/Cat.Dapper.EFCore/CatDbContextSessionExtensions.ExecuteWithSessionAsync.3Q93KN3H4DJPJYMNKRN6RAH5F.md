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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.DAPPER](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Dapper\.EFCore Assembly](index.md 'index') >> [Cat\.Dapper\.EFCore Namespace](Cat.Dapper.EFCore.md 'Cat\.Dapper\.EFCore') >> [CatDbContextSessionExtensions Class](CatDbContextSessionExtensions.md 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions')

## CatDbContextSessionExtensions\.ExecuteWithSessionAsync\<TResponse\>\(this DbContext, ICatDbSession, Func\<CancellationToken,Task\<TResponse\>\>, CancellationToken, IsolationLevel\) Method

Starts a transaction on the context, runs the work on the session inside it, saves the context and commits,
when the response of the work succeeded\. A failed response and an exception roll everything back\.

```csharp
public static System.Threading.Tasks.Task<TResponse> ExecuteWithSessionAsync<TResponse>(this Microsoft.EntityFrameworkCore.DbContext context, Cat.Dapper.Abstractions.ICatDbSession session, System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<TResponse>> work, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken), System.Data.IsolationLevel isolationLevel=System.Data.IsolationLevel.Unspecified)
    where TResponse : Cat.Responses.Abstractions.ICatResponse;
```
#### Type parameters

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).TResponse'></a>

`TResponse`

The response of the work\.
#### Parameters

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).context'></a>

`context` [Microsoft\.EntityFrameworkCore\.DbContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext 'Microsoft\.EntityFrameworkCore\.DbContext')

The context to save and to start the transaction on\.

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).session'></a>

`session` [ICatDbSession](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbSession.md 'Cat\.Dapper\.Abstractions\.ICatDbSession')

The session that the work runs on\. It has to implement [ICatDbTransactionReceiver](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbTransactionReceiver.md 'Cat\.Dapper\.Abstractions\.ICatDbTransactionReceiver')\.

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).work'></a>

`work` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[TResponse](CatDbContextSessionExtensions.ExecuteWithSessionAsync.3Q93KN3H4DJPJYMNKRN6RAH5F.md#Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).TResponse 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions\.ExecuteWithSessionAsync\<TResponse\>\(this Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<TResponse\>\>, System\.Threading\.CancellationToken, System\.Data\.IsolationLevel\)\.TResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

The work\. It gets the token to pass on\.

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).isolationLevel'></a>

`isolationLevel` [System\.Data\.IsolationLevel](https://learn.microsoft.com/en-us/dotnet/api/system.data.isolationlevel 'System\.Data\.IsolationLevel')

The isolation level of the transaction\. The default is the default of the database\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[TResponse](CatDbContextSessionExtensions.ExecuteWithSessionAsync.3Q93KN3H4DJPJYMNKRN6RAH5F.md#Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).TResponse 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions\.ExecuteWithSessionAsync\<TResponse\>\(this Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<TResponse\>\>, System\.Threading\.CancellationToken, System\.Data\.IsolationLevel\)\.TResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The response of the work\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
Thrown when [context](CatDbContextSessionExtensions.ExecuteWithSessionAsync.3Q93KN3H4DJPJYMNKRN6RAH5F.md#Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).context 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions\.ExecuteWithSessionAsync\<TResponse\>\(this Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<TResponse\>\>, System\.Threading\.CancellationToken, System\.Data\.IsolationLevel\)\.context'), [session](CatDbContextSessionExtensions.ExecuteWithSessionAsync.3Q93KN3H4DJPJYMNKRN6RAH5F.md#Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).session 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions\.ExecuteWithSessionAsync\<TResponse\>\(this Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<TResponse\>\>, System\.Threading\.CancellationToken, System\.Data\.IsolationLevel\)\.session') or [work](CatDbContextSessionExtensions.ExecuteWithSessionAsync.3Q93KN3H4DJPJYMNKRN6RAH5F.md#Cat.Dapper.EFCore.CatDbContextSessionExtensions.ExecuteWithSessionAsync_TResponse_(thisMicrosoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Threading.CancellationToken,System.Data.IsolationLevel).work 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions\.ExecuteWithSessionAsync\<TResponse\>\(this Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<TResponse\>\>, System\.Threading\.CancellationToken, System\.Data\.IsolationLevel\)\.work') is `null`\.

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
Thrown when the session cannot take over a transaction, when a transaction is already running on the context or the session,
or when the context already tracks something\.

### Remarks

Pass the context that holds the outbox and the inbox tables, so a sent message and the mark of the inbox commit with the work.

The whole call runs inside the execution strategy of the context, so it works with and without retries. A retry runs
the work again, so the work has to be safe to run twice. A connection that drops during a commit can also run it twice.

The context may not track anything yet, because a retry clears it. Load entities inside the work, or without tracking.