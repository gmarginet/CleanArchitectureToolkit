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
  
##### >> [Cat\.Dapper\.PostgreSQL Assembly](index.md 'index') >> [Cat\.Dapper\.PostgreSQL Namespace](Cat.Dapper.PostgreSQL.md 'Cat\.Dapper\.PostgreSQL') >> [PostgreSQLBulkExtensions Class](PostgreSQLBulkExtensions.md 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions')

## PostgreSQLBulkExtensions\.BulkDeleteAsync Method

| Overloads | |
| :--- | :--- |
| [BulkDeleteAsync&lt;T&gt;\(this ICatDbSession, IEnumerable&lt;T&gt;, string, IEnumerable&lt;string&gt;, int, Nullable&lt;int&gt;, CancellationToken\)](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken) 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<T\>, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)') | Deletes the rows of the table that match the given rows on the key columns\. It covers a composite key\. |
| [BulkDeleteAsync&lt;TKey&gt;\(this ICatDbSession, IEnumerable&lt;TKey&gt;, string, string, int, Nullable&lt;int&gt;, CancellationToken\)](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken) 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<TKey\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<TKey\>, string, string, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)') | Deletes the rows of the table whose key column holds one of the given values\. |

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken)'></a>

## PostgreSQLBulkExtensions\.BulkDeleteAsync\<T\>\(this ICatDbSession, IEnumerable\<T\>, string, IEnumerable\<string\>, int, Nullable\<int\>, CancellationToken\) Method

Deletes the rows of the table that match the given rows on the key columns\. It covers a composite key\.

```csharp
public static System.Threading.Tasks.Task<int> BulkDeleteAsync<T>(this Cat.Dapper.Abstractions.ICatDbSession session, System.Collections.Generic.IEnumerable<T> rows, string table, System.Collections.Generic.IEnumerable<string> keyColumns, int batchSize=0, System.Nullable<int> timeoutSeconds=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Type parameters

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).T'></a>

`T`

The row class\. Its properties belong to the columns as in a query of Dapper\.
#### Parameters

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).session'></a>

`session` [ICatDbSession](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbSession.md 'Cat\.Dapper\.Abstractions\.ICatDbSession')

The session to run on\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).rows'></a>

`rows` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[T](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).T 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<T\>, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The rows to delete\. Only the key columns are read\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).table'></a>

`table` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The target table, such as `public.Orders`\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).keyColumns'></a>

`keyColumns` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The columns that identify a row\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of rows in one `COPY` to the temporary table\. 0 sends them all in one\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).timeoutSeconds'></a>

`timeoutSeconds` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The timeout in seconds, or `null` for the default\. 0 means no timeout\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted rows\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
Thrown when [session](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).session 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<T\>, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.session'), [rows](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).rows 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<T\>, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.rows'), [table](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).table 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<T\>, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.table') or [keyColumns](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_T_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_T_,string,System.Collections.Generic.IEnumerable_string_,int,System.Nullable_int_,System.Threading.CancellationToken).keyColumns 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<T\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<T\>, string, System\.Collections\.Generic\.IEnumerable\<string\>, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.keyColumns') is `null`\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Thrown when a name is not valid, or a property or a name matches no column\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken)'></a>

## PostgreSQLBulkExtensions\.BulkDeleteAsync\<TKey\>\(this ICatDbSession, IEnumerable\<TKey\>, string, string, int, Nullable\<int\>, CancellationToken\) Method

Deletes the rows of the table whose key column holds one of the given values\.

```csharp
public static System.Threading.Tasks.Task<int> BulkDeleteAsync<TKey>(this Cat.Dapper.Abstractions.ICatDbSession session, System.Collections.Generic.IEnumerable<TKey> keys, string table, string keyColumn, int batchSize=0, System.Nullable<int> timeoutSeconds=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Type parameters

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).TKey'></a>

`TKey`

The type of the key values, such as `Guid` or `int`\. It must match the type of the column\.
#### Parameters

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).session'></a>

`session` [ICatDbSession](../../../Cat.Dapper/namespaces/Cat.Dapper.Abstractions/ICatDbSession.md 'Cat\.Dapper\.Abstractions\.ICatDbSession')

The session to run on\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).keys'></a>

`keys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TKey](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).TKey 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<TKey\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<TKey\>, string, string, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.TKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The key values of the rows to delete\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).table'></a>

`table` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The target table, such as `public.Orders`\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).keyColumn'></a>

`keyColumn` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key column\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of rows in one `COPY` to the temporary table\. 0 sends them all in one\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).timeoutSeconds'></a>

`timeoutSeconds` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The timeout in seconds, or `null` for the default\. 0 means no timeout\.

<a name='Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

Token to cancel the work\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted rows\.

#### Exceptions

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
Thrown when [session](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).session 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<TKey\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<TKey\>, string, string, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.session'), [keys](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).keys 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<TKey\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<TKey\>, string, string, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.keys'), [table](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).table 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<TKey\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<TKey\>, string, string, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.table') or [keyColumn](PostgreSQLBulkExtensions.BulkDeleteAsync.md#Cat.Dapper.PostgreSQL.PostgreSQLBulkExtensions.BulkDeleteAsync_TKey_(thisCat.Dapper.Abstractions.ICatDbSession,System.Collections.Generic.IEnumerable_TKey_,string,string,int,System.Nullable_int_,System.Threading.CancellationToken).keyColumn 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkExtensions\.BulkDeleteAsync\<TKey\>\(this Cat\.Dapper\.Abstractions\.ICatDbSession, System\.Collections\.Generic\.IEnumerable\<TKey\>, string, string, int, System\.Nullable\<int\>, System\.Threading\.CancellationToken\)\.keyColumn') is `null`\.

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Thrown when a name is not valid\.