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
  
##### >> [Cat\.Sql\.Cdc Assembly](index.md 'index') >> [Cat\.Sql\.Cdc Namespace](Cat.Sql.Cdc.md 'Cat\.Sql\.Cdc') >> [CatCdcBuilder Class](CatCdcBuilder.md 'Cat\.Sql\.Cdc\.CatCdcBuilder')

## CatCdcBuilder Constructors

| Overloads | |
| :--- | :--- |
| [CatCdcBuilder\(\)](CatCdcBuilder.CatCdcBuilder.md#Cat.Sql.Cdc.CatCdcBuilder.CatCdcBuilder() 'Cat\.Sql\.Cdc\.CatCdcBuilder\.CatCdcBuilder\(\)') | Creates an empty builder\. |
| [CatCdcBuilder\(\)](CatCdcBuilder.CatCdcBuilder.md#Cat.Sql.Cdc.CatCdcBuilder.CatCdcBuilder() 'Cat\.Sql\.Cdc\.CatCdcBuilder\.CatCdcBuilder\(\)') | |
| [CatCdcBuilder\(List&lt;CatCdcTable&gt;\)](CatCdcBuilder.CatCdcBuilder.md#Cat.Sql.Cdc.CatCdcBuilder.CatCdcBuilder(System.Collections.Generic.List_Cat.Sql.Cdc.CatCdcTable_) 'Cat\.Sql\.Cdc\.CatCdcBuilder\.CatCdcBuilder\(System\.Collections\.Generic\.List\<Cat\.Sql\.Cdc\.CatCdcTable\>\)') | Creates a builder that adds to the tables of an earlier call, so a table added twice is found\. |

<a name='Cat.Sql.Cdc.CatCdcBuilder.CatCdcBuilder()'></a>

## CatCdcBuilder\(\) Constructor

Creates an empty builder\.

```csharp
public CatCdcBuilder();
```

<a name='Cat.Sql.Cdc.CatCdcBuilder.CatCdcBuilder()'></a>

## CatCdcBuilder\(\) Constructor

```csharp
static CatCdcBuilder();
```

<a name='Cat.Sql.Cdc.CatCdcBuilder.CatCdcBuilder(System.Collections.Generic.List_Cat.Sql.Cdc.CatCdcTable_)'></a>

## CatCdcBuilder\(List\<CatCdcTable\>\) Constructor

Creates a builder that adds to the tables of an earlier call, so a table added twice is found\.

```csharp
internal CatCdcBuilder(System.Collections.Generic.List<Cat.Sql.Cdc.CatCdcTable> tables);
```
#### Parameters

<a name='Cat.Sql.Cdc.CatCdcBuilder.CatCdcBuilder(System.Collections.Generic.List_Cat.Sql.Cdc.CatCdcTable_).tables'></a>

`tables` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[CatCdcTable](CatCdcTable.md 'Cat\.Sql\.Cdc\.CatCdcTable')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')