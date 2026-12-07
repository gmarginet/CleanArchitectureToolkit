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
  
##### >> [Cat\.EFCore\.Entities\.SqlServer Assembly](index.md 'index') >> [Cat\.EFCore\.Entities\.SqlServer Namespace](Cat.EFCore.Entities.SqlServer.md 'Cat\.EFCore\.Entities\.SqlServer')

## CatSqlServerEntityBase Class

Base class for entities that live in a regular SQL Server table\.

```csharp
public class CatSqlServerEntityBase : Cat.EFCore.Entities.CatEntityBase
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [CatEntityBase](../../../Cat.EFCore/namespaces/Cat.EFCore.Entities/CatEntityBase.md 'Cat\.EFCore\.Entities\.CatEntityBase') → CatSqlServerEntityBase

Derived  
↳ [CatTemporalEntityBase](CatTemporalEntityBase.md 'Cat\.EFCore\.Entities\.SqlServer\.CatTemporalEntityBase')

### Remarks
[Id](../../../Cat.EFCore/namespaces/Cat.EFCore.Entities/CatEntityBase.Id.md 'Cat\.EFCore\.Entities\.CatEntityBase\.Id') gets a time ordered [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') in the byte order of SQL Server,
            which sorts a `uniqueidentifier` on its last six bytes first\. New ids therefore land at the end of the index\.
            The text form of such an id does not read as a UUID version 7\.

| Constructors | |
| :--- | :--- |
| [CatSqlServerEntityBase\(\)](CatSqlServerEntityBase.CatSqlServerEntityBase().md 'Cat\.EFCore\.Entities\.SqlServer\.CatSqlServerEntityBase\.CatSqlServerEntityBase\(\)') | Creates the entity with a new id\. |
