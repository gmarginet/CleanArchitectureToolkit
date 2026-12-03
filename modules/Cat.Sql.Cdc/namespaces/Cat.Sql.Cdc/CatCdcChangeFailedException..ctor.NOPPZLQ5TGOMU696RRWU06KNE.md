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
  
##### >> [Cat\.Sql\.Cdc Assembly](index.md 'index') >> [Cat\.Sql\.Cdc Namespace](Cat.Sql.Cdc.md 'Cat\.Sql\.Cdc') >> [CatCdcChangeFailedException Class](CatCdcChangeFailedException.md 'Cat\.Sql\.Cdc\.CatCdcChangeFailedException')

## CatCdcChangeFailedException\(string, CatChange, int, bool, TimeSpan, Exception\) Constructor

```csharp
public CatCdcChangeFailedException(string table, Cat.Sql.Cdc.Abstractions.CatChange change, int attempts, bool givenUp, System.TimeSpan retryAfter, System.Exception innerException);
```
#### Parameters

<a name='Cat.Sql.Cdc.CatCdcChangeFailedException.CatCdcChangeFailedException(string,Cat.Sql.Cdc.Abstractions.CatChange,int,bool,System.TimeSpan,System.Exception).table'></a>

`table` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.Sql.Cdc.CatCdcChangeFailedException.CatCdcChangeFailedException(string,Cat.Sql.Cdc.Abstractions.CatChange,int,bool,System.TimeSpan,System.Exception).change'></a>

`change` [CatChange](../../../Cat.Sql.Cdc/namespaces/Cat.Sql.Cdc.Abstractions/CatChange.md 'Cat\.Sql\.Cdc\.Abstractions\.CatChange')

<a name='Cat.Sql.Cdc.CatCdcChangeFailedException.CatCdcChangeFailedException(string,Cat.Sql.Cdc.Abstractions.CatChange,int,bool,System.TimeSpan,System.Exception).attempts'></a>

`attempts` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='Cat.Sql.Cdc.CatCdcChangeFailedException.CatCdcChangeFailedException(string,Cat.Sql.Cdc.Abstractions.CatChange,int,bool,System.TimeSpan,System.Exception).givenUp'></a>

`givenUp` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='Cat.Sql.Cdc.CatCdcChangeFailedException.CatCdcChangeFailedException(string,Cat.Sql.Cdc.Abstractions.CatChange,int,bool,System.TimeSpan,System.Exception).retryAfter'></a>

`retryAfter` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='Cat.Sql.Cdc.CatCdcChangeFailedException.CatCdcChangeFailedException(string,Cat.Sql.Cdc.Abstractions.CatChange,int,bool,System.TimeSpan,System.Exception).innerException'></a>

`innerException` [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')