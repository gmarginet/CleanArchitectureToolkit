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
  
##### >> [Cat\.Dapper\.PostgreSQL Assembly](index.md 'index') >> [Cat\.Dapper\.PostgreSQL Namespace](Cat.Dapper.PostgreSQL.md 'Cat\.Dapper\.PostgreSQL') >> [PostgreSQLPagingExtensions Class](PostgreSQLPagingExtensions.md 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions')

## PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this ICatDbSession, string, string, int, int, object, CancellationToken, Nullable\<int\>\) Method

Counts all rows, then reads one page of them, in one round trip to the database\.

```csharp
public static System.Threading.Tasks.Task<Cat.Responses.Abstractions.ICatPagedList<T>> QueryPagedAsync<T>(this Cat.Dapper.Abstractions.ICatDbSession session, string sql, string orderBy, int pageNumber, int pageSize, object? param=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken), System.Nullable<int> timeoutSeconds=null);
```
#### Type parameters

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).T'></a>

`T`

The result class\. Dapper maps the columns to its properties by name\.
#### Parameters

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).session'></a>

`session` [ICatDbSession](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbSession.md 'Cat\.Dapper\.Abstractions\.ICatDbSession')

The session to run the SQL on\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).sql'></a>

`sql` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A `SELECT` statement without an `ORDER BY`, with or without `WITH` in front of it\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).orderBy'></a>

`orderBy` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The columns to sort on, such as `CreatedAt DESC, Id`\. Make the order unique, otherwise the pages have no stable order\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).pageNumber'></a>

`pageNumber` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the page to read\. The first page is 1\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).pageSize'></a>

`pageSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of rows on a page\. The method only refuses a size below 1\. Set the largest size in the validator of the request, such as `InclusiveBetween(1, 100)` of Cat\.Validators, or a caller can read the whole table\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).param'></a>

`param` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

An object whose properties are the parameters of the SQL, or `null`\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).timeoutSeconds'></a>

`timeoutSeconds` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The timeout in seconds, or `null` for the default of Dapper and the driver\. 0 means no timeout\. Pass it by name\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[Cat\.Responses\.Abstractions\.ICatPagedList&lt;](../../../Cat.Responses/namespaces/Cat.Responses.Abstractions/ICatPagedList_TList_.md 'Cat\.Responses\.Abstractions\.ICatPagedList\`1')[T](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).T 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.T')[&gt;](../../../Cat.Responses/namespaces/Cat.Responses.Abstractions/ICatPagedList_TList_.md 'Cat\.Responses\.Abstractions\.ICatPagedList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The page, with the total row count of the whole statement\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
Thrown when [session](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).session 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.session'), [sql](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).sql 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.sql') or [orderBy](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).orderBy 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.orderBy') is `null`\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
Thrown when [pageNumber](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).pageNumber 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.pageNumber') or [pageSize](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).pageSize 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.pageSize') is less than 1\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Thrown when a named query behind `WITH` inserts, updates, deletes or merges\.

### Remarks
Give the statement without an `ORDER BY`, because the helper wraps it to count the rows and adds the order itself\.
Every column needs a name of its own, and the statement may start with `WITH`\.
The helper puts that part in front of the count query and of the page query, so the database runs it twice\.
A named query there may only read\.
A semicolon or a comment at the end is removed from the copy of the statement that runs\.
Pass values through [param](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).param 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.param')\. The [sql](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).sql 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.sql') and [orderBy](PostgreSQLPagingExtensions.QueryPagedAsync.U6S3YD8PTWWL6UMEV8M39LU68.md#Cat.Dapper.PostgreSQL.PostgreSQLPagingExtensions.QueryPagedAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,string,string,int,int,object,System.Threading.CancellationToken,System.Nullable_int_).orderBy 'Cat\.Dapper\.PostgreSQL\.PostgreSQLPagingExtensions\.QueryPagedAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, string, string, int, int, object, System\.Threading\.CancellationToken, System\.Nullable\<int\>\)\.orderBy') are added to the SQL text as they are,
so they must be constants of the handler and never come from user input\.