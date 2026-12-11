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

## BulkColumn Class

One column of a bulk call: its name, the type of its values and how to read it from a row\.

```csharp
internal sealed class BulkColumn
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BulkColumn

| Constructors | |
| :--- | :--- |
| [BulkColumn\(string, Type, Func&lt;object,object&gt;, bool, string, bool\)](BulkColumn..ctor.HYHMEHZJTMI806WVHLLC2D1L4.md 'Cat\.Dapper\.BulkColumn\.BulkColumn\(string, System\.Type, System\.Func\<object,object\>, bool, string, bool\)') | |

| Properties | |
| :--- | :--- |
| [DatabaseFilled](BulkColumn.DatabaseFilled.md 'Cat\.Dapper\.BulkColumn\.DatabaseFilled') | True for a column that the database fills, such as an identity\. A bulk operation never writes it\. |
| [DataType](BulkColumn.DataType.md 'Cat\.Dapper\.BulkColumn\.DataType') | The type name of the column, for a type that the database cannot tell from the value\. |
| [FieldType](BulkColumn.FieldType.md 'Cat\.Dapper\.BulkColumn\.FieldType') | |
| [Getter](BulkColumn.Getter.md 'Cat\.Dapper\.BulkColumn\.Getter') | |
| [HasSetter](BulkColumn.HasSetter.md 'Cat\.Dapper\.BulkColumn\.HasSetter') | Dapper only maps a property with a setter\. |
| [Name](BulkColumn.Name.md 'Cat\.Dapper\.BulkColumn\.Name') | The property name for a column of a row class, and the name in the table once the column is bound to one\. |

| Methods | |
| :--- | :--- |
| [BindTo\(TableColumn\)](BulkColumn.BindTo.TFGJ19IEIO4CG22OQ8XQZRYK5.md 'Cat\.Dapper\.BulkColumn\.BindTo\(Cat\.Dapper\.TableColumn\)') | |
