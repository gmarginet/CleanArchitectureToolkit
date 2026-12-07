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
  
##### >> [Cat\.EFCore\.Queries Assembly](index.md 'index') >> [Cat\.EFCore\.Queries Namespace](Cat.EFCore.Queries.md 'Cat\.EFCore\.Queries') >> [CatEfQueryHandlerBase&lt;TDbContext,TQuery,TQueryResult&gt; Class](CatEfQueryHandlerBase_TDbContext,TQuery,TQueryResult_.md 'Cat\.EFCore\.Queries\.CatEfQueryHandlerBase\<TDbContext,TQuery,TQueryResult\>')

## CatEfQueryHandlerBase\<TDbContext,TQuery,TQueryResult\>\.Set\<TEntity\>\(\) Method

Gives the entities of one type to start a query on\.
They are tracked when [TrackChanges](CatEfQueryHandlerBase_TDbContext,TQuery,TQueryResult_.TrackChanges.md 'Cat\.EFCore\.Queries\.CatEfQueryHandlerBase\<TDbContext,TQuery,TQueryResult\>\.TrackChanges') is `true`, and not tracked when it is `false`,
whatever the context does by default\.

```csharp
protected System.Linq.IQueryable<TEntity> Set<TEntity>()
    where TEntity : class;
```
#### Type parameters

<a name='Cat.EFCore.Queries.CatEfQueryHandlerBase_TDbContext,TQuery,TQueryResult_.Set_TEntity_().TEntity'></a>

`TEntity`

The entity type\.

#### Returns
[System\.Linq\.IQueryable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.linq.iqueryable-1 'System\.Linq\.IQueryable\`1')[TEntity](CatEfQueryHandlerBase_TDbContext,TQuery,TQueryResult_.Set_TEntity_().md#Cat.EFCore.Queries.CatEfQueryHandlerBase_TDbContext,TQuery,TQueryResult_.Set_TEntity_().TEntity 'Cat\.EFCore\.Queries\.CatEfQueryHandlerBase\<TDbContext,TQuery,TQueryResult\>\.Set\<TEntity\>\(\)\.TEntity')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.linq.iqueryable-1 'System\.Linq\.IQueryable\`1')  
A query on the entity set\.