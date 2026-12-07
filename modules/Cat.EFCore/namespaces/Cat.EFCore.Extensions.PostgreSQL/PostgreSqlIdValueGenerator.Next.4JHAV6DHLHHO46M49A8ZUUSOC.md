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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.EFCORE](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.EFCore\.Extensions\.PostgreSQL Assembly](index.md 'index') >> [Cat\.EFCore\.Extensions\.PostgreSQL Namespace](Cat.EFCore.Extensions.PostgreSQL.md 'Cat\.EFCore\.Extensions\.PostgreSQL') >> [PostgreSqlIdValueGenerator Class](PostgreSqlIdValueGenerator.md 'Cat\.EFCore\.Extensions\.PostgreSQL\.PostgreSqlIdValueGenerator')

## PostgreSqlIdValueGenerator\.Next\(EntityEntry\) Method

Template method to be overridden by implementations to perform value generation\.

```csharp
public override System.Guid Next(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry);
```
#### Parameters

<a name='Cat.EFCore.Extensions.PostgreSQL.PostgreSqlIdValueGenerator.Next(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry).entry'></a>

`entry` [Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.changetracking.entityentry 'Microsoft\.EntityFrameworkCore\.ChangeTracking\.EntityEntry')

The change tracking entry of the entity for which the value is being generated\.

#### Returns
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')  
The generated value\.

### Remarks
See [EF Core value generation](https://aka.ms/efcore-docs-value-generation 'https://aka\.ms/efcore\-docs\-value\-generation') for more information and examples\.