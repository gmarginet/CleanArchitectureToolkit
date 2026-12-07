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
  
##### >> [Cat\.EFCore\.Extensions\.PostgreSQL Assembly](index.md 'index') >> [Cat\.EFCore\.Extensions\.PostgreSQL Namespace](Cat.EFCore.Extensions.PostgreSQL.md 'Cat\.EFCore\.Extensions\.PostgreSQL')

## ModelBuilderExtensions Class

Extension methods on [Microsoft\.EntityFrameworkCore\.ModelBuilder](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.modelbuilder 'Microsoft\.EntityFrameworkCore\.ModelBuilder') that apply the standard Cat table setup on PostgreSQL\.

```csharp
public static class ModelBuilderExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ModelBuilderExtensions

| Methods | |
| :--- | :--- |
| [ConfigureCatEntity&lt;TEntity&gt;\(this ModelBuilder, string, string, Action&lt;EntityTypeBuilder&lt;TEntity&gt;&gt;\)](ModelBuilderExtensions.ConfigureCatEntity.md#Cat.EFCore.Extensions.PostgreSQL.ModelBuilderExtensions.ConfigureCatEntity_TEntity_(thisMicrosoft.EntityFrameworkCore.ModelBuilder,string,string,System.Action_Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder_TEntity__) 'Cat\.EFCore\.Extensions\.PostgreSQL\.ModelBuilderExtensions\.ConfigureCatEntity\<TEntity\>\(this Microsoft\.EntityFrameworkCore\.ModelBuilder, string, string, System\.Action\<Microsoft\.EntityFrameworkCore\.Metadata\.Builders\.EntityTypeBuilder\<TEntity\>\>\)') | Configures an entity with an explicit table name and schema\. |
| [ConfigureCatEntity&lt;TEntity&gt;\(this ModelBuilder, string, string, Action&lt;EntityTypeBuilder&lt;TEntity&gt;&gt;, Action&lt;TableBuilder&lt;TEntity&gt;&gt;\)](ModelBuilderExtensions.ConfigureCatEntity.md#Cat.EFCore.Extensions.PostgreSQL.ModelBuilderExtensions.ConfigureCatEntity_TEntity_(thisMicrosoft.EntityFrameworkCore.ModelBuilder,string,string,System.Action_Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder_TEntity__,System.Action_Microsoft.EntityFrameworkCore.Metadata.Builders.TableBuilder_TEntity__) 'Cat\.EFCore\.Extensions\.PostgreSQL\.ModelBuilderExtensions\.ConfigureCatEntity\<TEntity\>\(this Microsoft\.EntityFrameworkCore\.ModelBuilder, string, string, System\.Action\<Microsoft\.EntityFrameworkCore\.Metadata\.Builders\.EntityTypeBuilder\<TEntity\>\>, System\.Action\<Microsoft\.EntityFrameworkCore\.Metadata\.Builders\.TableBuilder\<TEntity\>\>\)') | |
| [ConfigureCatEntity&lt;TEntity&gt;\(this ModelBuilder, string, Action&lt;EntityTypeBuilder&lt;TEntity&gt;&gt;\)](ModelBuilderExtensions.ConfigureCatEntity.md#Cat.EFCore.Extensions.PostgreSQL.ModelBuilderExtensions.ConfigureCatEntity_TEntity_(thisMicrosoft.EntityFrameworkCore.ModelBuilder,string,System.Action_Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder_TEntity__) 'Cat\.EFCore\.Extensions\.PostgreSQL\.ModelBuilderExtensions\.ConfigureCatEntity\<TEntity\>\(this Microsoft\.EntityFrameworkCore\.ModelBuilder, string, System\.Action\<Microsoft\.EntityFrameworkCore\.Metadata\.Builders\.EntityTypeBuilder\<TEntity\>\>\)') | Configures an entity with an explicit table name\. The schema comes from the entity, then from the default schema of the model, and falls back to `public`\. Call `HasDefaultSchema` before this method\. |
| [ConfigureCatEntity&lt;TEntity&gt;\(this ModelBuilder, Action&lt;EntityTypeBuilder&lt;TEntity&gt;&gt;\)](ModelBuilderExtensions.ConfigureCatEntity.md#Cat.EFCore.Extensions.PostgreSQL.ModelBuilderExtensions.ConfigureCatEntity_TEntity_(thisMicrosoft.EntityFrameworkCore.ModelBuilder,System.Action_Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder_TEntity__) 'Cat\.EFCore\.Extensions\.PostgreSQL\.ModelBuilderExtensions\.ConfigureCatEntity\<TEntity\>\(this Microsoft\.EntityFrameworkCore\.ModelBuilder, System\.Action\<Microsoft\.EntityFrameworkCore\.Metadata\.Builders\.EntityTypeBuilder\<TEntity\>\>\)') | Configures an entity with the table name and schema already known to the model\. The schema falls back to the default schema of the model, and then to `public`\. Call `HasDefaultSchema` before this method\. Sets the primary key on [Id](../../../Cat.EFCore/namespaces/Cat.EFCore.Entities/CatEntityBase.Id.md 'Cat\.EFCore\.Entities\.CatEntityBase\.Id') and a unique index on the identity column [SequenceId](../../../Cat.EFCore/namespaces/Cat.EFCore.Entities/CatEntityBase.SequenceId.md 'Cat\.EFCore\.Entities\.CatEntityBase\.SequenceId')\. PostgreSQL has no clustered index\. |
| [ConfigureCatReferenceEntity&lt;TEntity&gt;\(this ModelBuilder, string, string\)](ModelBuilderExtensions.ConfigureCatReferenceEntity.MB0F5VR3FY1FDJPF4J7LE4L92.md 'Cat\.EFCore\.Extensions\.PostgreSQL\.ModelBuilderExtensions\.ConfigureCatReferenceEntity\<TEntity\>\(this Microsoft\.EntityFrameworkCore\.ModelBuilder, string, string\)') | Configures an entity that maps a table owned by someone else\. Sets the primary key and excludes the table from migrations\. Use it to define foreign keys to a table of another service in a shared database\. The id is never generated and never inserted, so a new object on a navigation fails the save and does not write to the table of the owner\. |
