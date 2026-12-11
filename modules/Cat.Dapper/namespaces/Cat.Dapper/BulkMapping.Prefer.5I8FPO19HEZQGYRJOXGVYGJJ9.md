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
  
##### >> [Cat\.Dapper Assembly](index.md 'index') >> [Cat\.Dapper Namespace](Cat.Dapper.md 'Cat\.Dapper') >> [BulkMapping Class](BulkMapping.md 'Cat\.Dapper\.BulkMapping')

## BulkMapping\.Prefer\(IEnumerable\<TableColumn\>, string, StringComparison\) Method

```csharp
private static Cat.Dapper.TableColumn? Prefer(System.Collections.Generic.IEnumerable<Cat.Dapper.TableColumn> columns, string name, System.StringComparison comparison);
```
#### Parameters

<a name='Cat.Dapper.BulkMapping.Prefer(System.Collections.Generic.IEnumerable_Cat.Dapper.TableColumn_,string,System.StringComparison).columns'></a>

`columns` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[TableColumn](TableColumn.md 'Cat\.Dapper\.TableColumn')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

<a name='Cat.Dapper.BulkMapping.Prefer(System.Collections.Generic.IEnumerable_Cat.Dapper.TableColumn_,string,System.StringComparison).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Cat.Dapper.BulkMapping.Prefer(System.Collections.Generic.IEnumerable_Cat.Dapper.TableColumn_,string,System.StringComparison).comparison'></a>

`comparison` [System\.StringComparison](https://learn.microsoft.com/en-us/dotnet/api/system.stringcomparison 'System\.StringComparison')

#### Returns
[TableColumn](TableColumn.md 'Cat\.Dapper\.TableColumn')