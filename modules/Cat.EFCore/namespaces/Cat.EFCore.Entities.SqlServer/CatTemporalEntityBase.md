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

## CatTemporalEntityBase Class

Base class for entities that live in a temporal table\.
The database keeps the history of every change in a separate history table\.
The id is the same as of [CatSqlServerEntityBase](CatSqlServerEntityBase.md 'Cat\.EFCore\.Entities\.SqlServer\.CatSqlServerEntityBase')\.
The period properties exist on `net11.0` only, because EF Core 10 needs them as shadow properties\.

```csharp
public class CatTemporalEntityBase : Cat.EFCore.Entities.SqlServer.CatSqlServerEntityBase
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [CatEntityBase](../../../Cat.EFCore/namespaces/Cat.EFCore.Entities/CatEntityBase.md 'Cat\.EFCore\.Entities\.CatEntityBase') → [CatSqlServerEntityBase](CatSqlServerEntityBase.md 'Cat\.EFCore\.Entities\.SqlServer\.CatSqlServerEntityBase') → CatTemporalEntityBase

| Properties | |
| :--- | :--- |
| [ValidFrom](CatTemporalEntityBase.ValidFrom.md 'Cat\.EFCore\.Entities\.SqlServer\.CatTemporalEntityBase\.ValidFrom') | The start of the period in which this version of the row was current\. EF Core and the database set it\. Do not set it yourself\. SQL Server stores it in UTC, and it comes back with [System\.DateTimeKind\.Unspecified](https://learn.microsoft.com/en-us/dotnet/api/system.datetimekind.unspecified 'System\.DateTimeKind\.Unspecified')\. A temporal query such as `TemporalAsOf` takes a time in UTC too\. |
| [ValidUntil](CatTemporalEntityBase.ValidUntil.md 'Cat\.EFCore\.Entities\.SqlServer\.CatTemporalEntityBase\.ValidUntil') | The end of the period in which this version of the row was current\. EF Core and the database set it\. Do not set it yourself\. SQL Server stores it in UTC, and it comes back with [System\.DateTimeKind\.Unspecified](https://learn.microsoft.com/en-us/dotnet/api/system.datetimekind.unspecified 'System\.DateTimeKind\.Unspecified')\. |
