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
  
##### >> [Cat\.EFCore\.Entities\.PostgreSQL Assembly](index.md 'index') >> [Cat\.EFCore\.Entities\.PostgreSQL Namespace](Cat.EFCore.Entities.PostgreSQL.md 'Cat\.EFCore\.Entities\.PostgreSQL')

## CatPostgreSqlEntityBase Class

Base class for entities that live in a PostgreSQL table\.

```csharp
public class CatPostgreSqlEntityBase : Cat.EFCore.Entities.CatEntityBase
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [CatEntityBase](../../../Cat.EFCore/namespaces/Cat.EFCore.Entities/CatEntityBase.md 'Cat\.EFCore\.Entities\.CatEntityBase') → CatPostgreSqlEntityBase

### Remarks
[Id](../../../Cat.EFCore/namespaces/Cat.EFCore.Entities/CatEntityBase.Id.md 'Cat\.EFCore\.Entities\.CatEntityBase\.Id') gets a time ordered [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') \(UUID version 7\)\.
            PostgreSQL sorts a `uuid` from its first byte, where the time is, so new ids land at the end of the index\.

| Constructors | |
| :--- | :--- |
| [CatPostgreSqlEntityBase\(\)](CatPostgreSqlEntityBase.CatPostgreSqlEntityBase().md 'Cat\.EFCore\.Entities\.PostgreSQL\.CatPostgreSqlEntityBase\.CatPostgreSqlEntityBase\(\)') | Creates the entity with a new id\. |
