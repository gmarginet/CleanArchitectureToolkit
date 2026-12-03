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
  
##### >> [Cat\.Sql\.Cdc Assembly](index.md 'index') >> [Cat\.Sql\.Cdc Namespace](Cat.Sql.Cdc.md 'Cat\.Sql\.Cdc')

## CatSqlCdcTelemetry Class

The meter of the module\. Add [SourceName](CatSqlCdcTelemetry.SourceName.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.SourceName') to your OpenTelemetry setup to collect the metrics\.

```csharp
public static class CatSqlCdcTelemetry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSqlCdcTelemetry

| Constructors | |
| :--- | :--- |
| [CatSqlCdcTelemetry\(\)](CatSqlCdcTelemetry.CatSqlCdcTelemetry().md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.CatSqlCdcTelemetry\(\)') | |

| Fields | |
| :--- | :--- |
| [Changes](CatSqlCdcTelemetry.Changes.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Changes') | |
| [ChangesName](CatSqlCdcTelemetry.ChangesName.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.ChangesName') | The name of the counter of the changes handed to the sink, with the tags `table` and `operation`\. |
| [Errors](CatSqlCdcTelemetry.Errors.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Errors') | |
| [ErrorsName](CatSqlCdcTelemetry.ErrorsName.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.ErrorsName') | The name of the counter of the errors, with the tags `table` and `kind`\. |
| [Lag](CatSqlCdcTelemetry.Lag.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Lag') | |
| [LagName](CatSqlCdcTelemetry.LagName.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.LagName') | The name of the gauge of the lag in seconds, with the tag `table`\. |
| [Meter](CatSqlCdcTelemetry.Meter.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Meter') | |
| [Pending](CatSqlCdcTelemetry.Pending.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Pending') | |
| [SourceName](CatSqlCdcTelemetry.SourceName.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.SourceName') | The name of the meter\. |

| Methods | |
| :--- | :--- |
| [Forget\(string\)](CatSqlCdcTelemetry.Forget.0UZN6T812TGUHC3N1ADZBFJFE.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Forget\(string\)') | |
| [Measure\(DateTimeOffset\)](CatSqlCdcTelemetry.Measure.DKJC8E4BILP0Z42LG91IUTJX4.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Measure\(System\.DateTimeOffset\)') | The lag of every table this instance owns, at [now](CatSqlCdcTelemetry.Measure.DKJC8E4BILP0Z42LG91IUTJX4.md#Cat.Sql.Cdc.CatSqlCdcTelemetry.Measure(System.DateTimeOffset).now 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Measure\(System\.DateTimeOffset\)\.now')\. A change with a commit time in the future, because the clocks differ, counts as zero\. |
| [RecordChange\(string, CatChangeOperation\)](CatSqlCdcTelemetry.RecordChange.VCRXNNNHETZ3414TRGZ76S3G2.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.RecordChange\(string, Cat\.Sql\.Cdc\.Abstractions\.CatChangeOperation\)') | |
| [RecordError\(string, string\)](CatSqlCdcTelemetry.RecordError.ZCFJYHMWHT63PCY5MOGV5V8ND.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.RecordError\(string, string\)') | |
| [SetCaughtUp\(string\)](CatSqlCdcTelemetry.SetCaughtUp.PCTTRJYHZ5ZC2EAGS6WSWL3Y8.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.SetCaughtUp\(string\)') | |
| [SetPending\(string, DateTimeOffset\)](CatSqlCdcTelemetry.SetPending.UB8PD7G8P19183HSLM7IZ3F5D.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.SetPending\(string, System\.DateTimeOffset\)') | |
