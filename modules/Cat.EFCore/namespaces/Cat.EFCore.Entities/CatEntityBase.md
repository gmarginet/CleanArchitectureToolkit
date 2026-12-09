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
  
##### >> [Cat\.EFCore\.Entities Assembly](index.md 'index') >> [Cat\.EFCore\.Entities Namespace](Cat.EFCore.Entities.md 'Cat\.EFCore\.Entities')

## CatEntityBase Class

The common part of the entities that live in a table you own\.
It gives every entity a unique id and a database generated sequence number\.
Do not derive from it\. Derive from the base class of your database instead:
`CatSqlServerEntityBase` or `CatTemporalEntityBase` on SQL Server, and `CatPostgreSqlEntityBase` on PostgreSQL\.
Use this class where code works with the entities of any database, such as in a generic constraint\.

```csharp
public abstract class CatEntityBase
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatEntityBase

| Constructors | |
| :--- | :--- |
| [CatEntityBase\(Guid\)](CatEntityBase..ctor.RZYYM66ZBXX5W17808NDHKBWD.md 'Cat\.EFCore\.Entities\.CatEntityBase\.CatEntityBase\(System\.Guid\)') | |

| Properties | |
| :--- | :--- |
| [Id](CatEntityBase.Id.md 'Cat\.EFCore\.Entities\.CatEntityBase\.Id') | Gets or sets the unique id of the entity\. It is the primary key, and on SQL Server a non\-clustered one\. A new time ordered [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid') is created when the entity is instantiated, in the order of the database of the base class, so the index on the id fills at the end and not at random places\. |
| [SequenceId](CatEntityBase.SequenceId.md 'Cat\.EFCore\.Entities\.CatEntityBase\.SequenceId') | Gets or sets the sequence number of the entity\. The database generates it as a `bigint` identity column\. On SQL Server it is the clustered index\. It never changes after the first save\. On SQL Server, entities added in one save get their numbers in no useful order, because EF Core sorts the rows of a batch by their [Id](CatEntityBase.Id.md 'Cat\.EFCore\.Entities\.CatEntityBase\.Id')\. Keep a property of your own when the order of such entities matters\. |
