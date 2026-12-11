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

## BulkMapping Class

Says which property of a row class belongs to which column of the target, with the rules that Dapper uses for queries\.

```csharp
internal sealed class BulkMapping
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BulkMapping

| Constructors | |
| :--- | :--- |
| [BulkMapping\(Type, BulkTarget\)](BulkMapping..ctor.7AABZLJJ5QM98WID3K7G2WU75.md 'Cat\.Dapper\.BulkMapping\.BulkMapping\(System\.Type, Cat\.Dapper\.BulkTarget\)') | |

| Fields | |
| :--- | :--- |
| [BackingFieldEnd](BulkMapping.BackingFieldEnd.md 'Cat\.Dapper\.BulkMapping\.BackingFieldEnd') | |
| [\_columns](BulkMapping._columns.md 'Cat\.Dapper\.BulkMapping\.\_columns') | |
| [\_properties](BulkMapping._properties.md 'Cat\.Dapper\.BulkMapping\.\_properties') | |
| [\_target](BulkMapping._target.md 'Cat\.Dapper\.BulkMapping\.\_target') | |
| [\_type](BulkMapping._type.md 'Cat\.Dapper\.BulkMapping\.\_type') | |

| Properties | |
| :--- | :--- |
| [Properties](BulkMapping.Properties.md 'Cat\.Dapper\.BulkMapping\.Properties') | |

| Methods | |
| :--- | :--- |
| [Add\(string, TableColumn\)](BulkMapping.Add.FHVYJEDKTE7EMLHDKRHA7FKUB.md 'Cat\.Dapper\.BulkMapping\.Add\(string, Cat\.Dapper\.TableColumn\)') | |
| [Bind\(BulkColumn\)](BulkMapping.Bind.PIMD3BSNCX15U02RMQVGFUECD.md 'Cat\.Dapper\.BulkMapping\.Bind\(Cat\.Dapper\.BulkColumn\)') | The property bound to its column\. |
| [NameMatches\(string, string\)](BulkMapping.NameMatches.ZXLZOFM7HV58SBTR362IZF44D.md 'Cat\.Dapper\.BulkMapping\.NameMatches\(string, string\)') | |
| [Prefer\(IEnumerable&lt;TableColumn&gt;, string, StringComparison\)](BulkMapping.Prefer.5I8FPO19HEZQGYRJOXGVYGJJ9.md 'Cat\.Dapper\.BulkMapping\.Prefer\(System\.Collections\.Generic\.IEnumerable\<Cat\.Dapper\.TableColumn\>, string, System\.StringComparison\)') | |
| [PropertyOfBackingField\(string\)](BulkMapping.PropertyOfBackingField.STADSEG5409O09BSGXIZAQ7I5.md 'Cat\.Dapper\.BulkMapping\.PropertyOfBackingField\(string\)') | |
| [Select\(IReadOnlyList&lt;string&gt;, string\)](BulkMapping.Select.Z35LLGBMG2V6PTISEVC40C9U5.md 'Cat\.Dapper\.BulkMapping\.Select\(System\.Collections\.Generic\.IReadOnlyList\<string\>, string\)') | The columns for a list of names\. A name is a column name or a property name\. |
