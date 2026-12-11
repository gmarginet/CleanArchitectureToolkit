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
  
##### >> [Cat\.Dapper Assembly](index.md 'index') >> [Cat\.Dapper Namespace](Cat.Dapper.md 'Cat\.Dapper') >> [SqlText Class](SqlText.md 'Cat\.Dapper\.SqlText')

## SqlText\.SplitWith\(string, SqlDialect\) Method

Splits a statement that starts with `WITH` into the named queries and the query behind them, so a helper can
put the named queries in front of a query of its own\. The statement must be trimmed with
[TrimStatementEnd\(string, SqlDialect\)](SqlText.TrimStatementEnd.9BHZLJDBYPHG1SITA21QQEGGE.md 'Cat\.Dapper\.SqlText\.TrimStatementEnd\(string, Cat\.Dapper\.SqlDialect\)') first\. A statement that does not start with `WITH`, or that has no query behind
the named queries, comes back with an empty first part, so the database reports the mistake\.

```csharp
internal static (string With,string Body) SplitWith(string statement, Cat.Dapper.SqlDialect dialect);
```
#### Parameters

<a name='Cat.Dapper.SqlText.SplitWith(string,Cat.Dapper.SqlDialect).statement'></a>

`statement` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.Dapper.SqlText.SplitWith(string,Cat.Dapper.SqlDialect).dialect'></a>

`dialect` [SqlDialect](SqlDialect.md 'Cat\.Dapper\.SqlDialect')

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
Thrown on PostgreSQL when a named query writes to the database\.