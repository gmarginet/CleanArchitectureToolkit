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
  
##### >> [Cat\.Dapper Assembly](index.md 'index') >> [Cat\.Dapper Namespace](Cat.Dapper.md 'Cat\.Dapper')

## BulkTarget Class

The table that a bulk call writes to\. Every database reads it in its own way\.

```csharp
internal sealed class BulkTarget
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BulkTarget

| Constructors | |
| :--- | :--- |
| [BulkTarget\(string, IReadOnlyList&lt;TableColumn&gt;, bool\)](BulkTarget..ctor.TYNUT13R0XXP5BUXHY8VB0RI5.md 'Cat\.Dapper\.BulkTarget\.BulkTarget\(string, System\.Collections\.Generic\.IReadOnlyList\<Cat\.Dapper\.TableColumn\>, bool\)') | |

| Properties | |
| :--- | :--- |
| [Columns](BulkTarget.Columns.md 'Cat\.Dapper\.BulkTarget\.Columns') | |
| [Partitioned](BulkTarget.Partitioned.md 'Cat\.Dapper\.BulkTarget\.Partitioned') | |
| [Table](BulkTarget.Table.md 'Cat\.Dapper\.BulkTarget\.Table') | |

| Methods | |
| :--- | :--- |
| [Find\(string\)](BulkTarget.Find.58RYT08W0IGANQ2K20UFRAFWC.md 'Cat\.Dapper\.BulkTarget\.Find\(string\)') | The column with the given name, or `null`\. An exact match wins, otherwise the case does not matter\. |
