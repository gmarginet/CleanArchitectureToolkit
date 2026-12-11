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
  
##### >> [Cat\.Dapper Assembly](index.md 'index') >> [Cat\.Dapper Namespace](Cat.Dapper.md 'Cat\.Dapper') >> [BulkPlan Class](BulkPlan.md 'Cat\.Dapper\.BulkPlan')

## BulkPlan\.Plan\(Type, IReadOnlyList\<string\>, IReadOnlyList\<string\>, bool, BulkTarget, Action\<string\>\) Method

Chooses the key columns and the columns to change\.

```csharp
internal static Cat.Dapper.ColumnPlan Plan(System.Type type, System.Collections.Generic.IReadOnlyList<string> keyColumns, System.Collections.Generic.IReadOnlyList<string>? updateColumns, bool allowNoUpdate, Cat.Dapper.BulkTarget target, System.Action<string> validateColumn);
```
#### Parameters

<a name='Cat.Dapper.BulkPlan.Plan(System.Type,System.Collections.Generic.IReadOnlyList_string_,System.Collections.Generic.IReadOnlyList_string_,bool,Cat.Dapper.BulkTarget,System.Action_string_).type'></a>

`type` [System\.Type](https://learn.microsoft.com/en-us/dotnet/api/system.type 'System\.Type')

<a name='Cat.Dapper.BulkPlan.Plan(System.Type,System.Collections.Generic.IReadOnlyList_string_,System.Collections.Generic.IReadOnlyList_string_,bool,Cat.Dapper.BulkTarget,System.Action_string_).keyColumns'></a>

`keyColumns` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='Cat.Dapper.BulkPlan.Plan(System.Type,System.Collections.Generic.IReadOnlyList_string_,System.Collections.Generic.IReadOnlyList_string_,bool,Cat.Dapper.BulkTarget,System.Action_string_).updateColumns'></a>

`updateColumns` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='Cat.Dapper.BulkPlan.Plan(System.Type,System.Collections.Generic.IReadOnlyList_string_,System.Collections.Generic.IReadOnlyList_string_,bool,Cat.Dapper.BulkTarget,System.Action_string_).allowNoUpdate'></a>

`allowNoUpdate` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='Cat.Dapper.BulkPlan.Plan(System.Type,System.Collections.Generic.IReadOnlyList_string_,System.Collections.Generic.IReadOnlyList_string_,bool,Cat.Dapper.BulkTarget,System.Action_string_).target'></a>

`target` [BulkTarget](BulkTarget.md 'Cat\.Dapper\.BulkTarget')

<a name='Cat.Dapper.BulkPlan.Plan(System.Type,System.Collections.Generic.IReadOnlyList_string_,System.Collections.Generic.IReadOnlyList_string_,bool,Cat.Dapper.BulkTarget,System.Action_string_).validateColumn'></a>

`validateColumn` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

#### Returns
[ColumnPlan](ColumnPlan.md 'Cat\.Dapper\.ColumnPlan')