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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SQL.CDC](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Sql\.Cdc Assembly](index.md 'index') >> [Cat\.Sql\.Cdc Namespace](Cat.Sql.Cdc.md 'Cat\.Sql\.Cdc') >> [SqlServerCdcDatabase Class](SqlServerCdcDatabase.md 'Cat\.Sql\.Cdc\.SqlServerCdcDatabase')

## SqlServerCdcDatabase\.ReadValue\(SqlDataReader, int\) Method

Reads one column\. A `geography`, `geometry` or `hierarchyid` column is a \.NET type of SQL Server that the client
can only turn into an object with `Microsoft.SqlServer.Types`, which the module does not reference\. Without it every read
of the table fails\. So those columns are read as their raw bytes\. A receiver turns them back with `Microsoft.SqlServer.Types`\.

```csharp
private static object ReadValue(Microsoft.Data.SqlClient.SqlDataReader reader, int ordinal);
```
#### Parameters

<a name='Cat.Sql.Cdc.SqlServerCdcDatabase.ReadValue(Microsoft.Data.SqlClient.SqlDataReader,int).reader'></a>

`reader` [Microsoft\.Data\.SqlClient\.SqlDataReader](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqldatareader 'Microsoft\.Data\.SqlClient\.SqlDataReader')

<a name='Cat.Sql.Cdc.SqlServerCdcDatabase.ReadValue(Microsoft.Data.SqlClient.SqlDataReader,int).ordinal'></a>

`ordinal` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

#### Returns
[System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')