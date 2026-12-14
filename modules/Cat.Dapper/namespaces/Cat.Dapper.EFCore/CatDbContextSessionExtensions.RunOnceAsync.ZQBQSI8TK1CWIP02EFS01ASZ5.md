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

## CatDbContextSessionExtensions\.RunOnceAsync\<TResponse\>\(DbContext, ICatDbSession, Func\<CancellationToken,Task\<TResponse\>\>, IsolationLevel, CancellationToken\) Method

```csharp
private static System.Threading.Tasks.Task<TResponse> RunOnceAsync<TResponse>(Microsoft.EntityFrameworkCore.DbContext context, Cat.Dapper.Abstractions.ICatDbSession session, System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<TResponse>> work, System.Data.IsolationLevel isolationLevel, System.Threading.CancellationToken cancellationToken)
    where TResponse : Cat.Responses.Abstractions.ICatResponse;
```
#### Type parameters

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).TResponse'></a>

`TResponse`
#### Parameters

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).context'></a>

`context` [Microsoft\.EntityFrameworkCore\.DbContext](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext 'Microsoft\.EntityFrameworkCore\.DbContext')

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).session'></a>

`session` [ICatDbSession](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbSession.md 'Cat\.Dapper\.Abstractions\.ICatDbSession')

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).work'></a>

`work` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[TResponse](CatDbContextSessionExtensions.RunOnceAsync.ZQBQSI8TK1CWIP02EFS01ASZ5.md#Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).TResponse 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions\.RunOnceAsync\<TResponse\>\(Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<TResponse\>\>, System\.Data\.IsolationLevel, System\.Threading\.CancellationToken\)\.TResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).isolationLevel'></a>

`isolationLevel` [System\.Data\.IsolationLevel](https://learn.microsoft.com/en-us/dotnet/api/system.data.isolationlevel 'System\.Data\.IsolationLevel')

<a name='Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[TResponse](CatDbContextSessionExtensions.RunOnceAsync.ZQBQSI8TK1CWIP02EFS01ASZ5.md#Cat.Dapper.EFCore.CatDbContextSessionExtensions.RunOnceAsync_TResponse_(Microsoft.EntityFrameworkCore.DbContext,Cat.Dapper.Abstractions.ICatDbSession,System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_TResponse__,System.Data.IsolationLevel,System.Threading.CancellationToken).TResponse 'Cat\.Dapper\.EFCore\.CatDbContextSessionExtensions\.RunOnceAsync\<TResponse\>\(Microsoft\.EntityFrameworkCore\.DbContext, Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<TResponse\>\>, System\.Data\.IsolationLevel, System\.Threading\.CancellationToken\)\.TResponse')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')