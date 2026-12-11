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
  
##### >> [Cat\.Dapper\.PostgreSQL Assembly](index.md 'index') >> [Cat\.Dapper\.PostgreSQL Namespace](Cat.Dapper.PostgreSQL.md 'Cat\.Dapper\.PostgreSQL') >> [PostgreSQLBulkSql Class](PostgreSQLBulkSql.md 'Cat\.Dapper\.PostgreSQL\.PostgreSQLBulkSql')

## PostgreSQLBulkSql\.ReadColumns Field

One row for each column of the table of the parameter `table`: its name, whether the database fills it,
the type name when it is `jsonb`, and whether the table is partitioned\. The database fills an identity, a generated column
and a column that gets its default from its own sequence, such as a `serial`\.

```csharp
internal const string ReadColumns = "
SELECT a.attname,
       a.attidentity <> '' OR a.attgenerated <> '' OR EXISTS (
           SELECT 1
           FROM pg_attrdef AS d
           JOIN pg_depend AS uses ON uses.classid = 'pg_attrdef'::regclass AND uses.objid = d.oid AND uses.refclassid = 'pg_class'::regclass
           JOIN pg_depend AS owns ON owns.classid = 'pg_class'::regclass AND owns.objid = uses.refobjid AND owns.refclassid = 'pg_class'::regclass
               AND owns.refobjid = d.adrelid AND owns.refobjsubid = d.adnum AND owns.deptype = 'a'
           WHERE d.adrelid = a.attrelid AND d.adnum = a.attnum),
       CASE WHEN COALESCE(NULLIF(y.typbasetype, 0), y.oid) = 'jsonb'::regtype THEN 'jsonb' END,
       c.relkind = 'p'
FROM pg_attribute AS a
JOIN pg_class AS c ON c.oid = a.attrelid
JOIN pg_type AS y ON y.oid = a.atttypid
WHERE a.attrelid = CAST(CAST(@table AS text) AS regclass) AND a.attnum > 0 AND NOT a.attisdropped
ORDER BY a.attnum;";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')