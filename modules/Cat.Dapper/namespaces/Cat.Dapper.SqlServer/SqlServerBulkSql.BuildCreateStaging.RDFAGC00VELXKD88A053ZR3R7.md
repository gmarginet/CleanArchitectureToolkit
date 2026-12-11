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
  
##### >> [Cat\.Dapper\.SqlServer Assembly](index.md 'index') >> [Cat\.Dapper\.SqlServer Namespace](Cat.Dapper.SqlServer.md 'Cat\.Dapper\.SqlServer') >> [SqlServerBulkSql Class](SqlServerBulkSql.md 'Cat\.Dapper\.SqlServer\.SqlServerBulkSql')

## SqlServerBulkSql\.BuildCreateStaging\(string, string, IEnumerable\<string\>, ICollection\<string\>, ICollection\<string\>\) Method

An empty copy of the target with only the given columns\. The types come from the target table\.
A column of [identities](SqlServerBulkSql.BuildCreateStaging.RDFAGC00VELXKD88A053ZR3R7.md#Cat.Dapper.SqlServer.SqlServerBulkSql.BuildCreateStaging(string,string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.ICollection_string_,System.Collections.Generic.ICollection_string_).identities 'Cat\.Dapper\.SqlServer\.SqlServerBulkSql\.BuildCreateStaging\(string, string, System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.ICollection\<string\>, System\.Collections\.Generic\.ICollection\<string\>\)\.identities') can only be a key\. It loses the identity, so it takes the values of the rows, also the null of a new row\.
`NULLIF` is there for the type of the column only, because no row is copied\.
A column of [rowVersions](SqlServerBulkSql.BuildCreateStaging.RDFAGC00VELXKD88A053ZR3R7.md#Cat.Dapper.SqlServer.SqlServerBulkSql.BuildCreateStaging(string,string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.ICollection_string_,System.Collections.Generic.ICollection_string_).rowVersions 'Cat\.Dapper\.SqlServer\.SqlServerBulkSql\.BuildCreateStaging\(string, string, System\.Collections\.Generic\.IEnumerable\<string\>, System\.Collections\.Generic\.ICollection\<string\>, System\.Collections\.Generic\.ICollection\<string\>\)\.rowVersions') becomes `binary(8)`, because the server gives a `rowversion` column a new value of its own\.

```csharp
internal static string BuildCreateStaging(string staging, string table, System.Collections.Generic.IEnumerable<string> columns, System.Collections.Generic.ICollection<string>? identities=null, System.Collections.Generic.ICollection<string>? rowVersions=null);
```
#### Parameters

<a name='Cat.Dapper.SqlServer.SqlServerBulkSql.BuildCreateStaging(string,string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.ICollection_string_,System.Collections.Generic.ICollection_string_).staging'></a>

`staging` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.Dapper.SqlServer.SqlServerBulkSql.BuildCreateStaging(string,string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.ICollection_string_,System.Collections.Generic.ICollection_string_).table'></a>

`table` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.Dapper.SqlServer.SqlServerBulkSql.BuildCreateStaging(string,string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.ICollection_string_,System.Collections.Generic.ICollection_string_).columns'></a>

`columns` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

<a name='Cat.Dapper.SqlServer.SqlServerBulkSql.BuildCreateStaging(string,string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.ICollection_string_,System.Collections.Generic.ICollection_string_).identities'></a>

`identities` [System\.Collections\.Generic\.ICollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')

<a name='Cat.Dapper.SqlServer.SqlServerBulkSql.BuildCreateStaging(string,string,System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.ICollection_string_,System.Collections.Generic.ICollection_string_).rowVersions'></a>

`rowVersions` [System\.Collections\.Generic\.ICollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icollection-1 'System\.Collections\.Generic\.ICollection\`1')

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')