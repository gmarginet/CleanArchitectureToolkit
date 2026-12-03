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
  
##### >> [Cat\.Sql\.Cdc Assembly](index.md 'index') >> [Cat\.Sql\.Cdc Namespace](Cat.Sql.Cdc.md 'Cat\.Sql\.Cdc') >> [CatSqlCdcTelemetry Class](CatSqlCdcTelemetry.md 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry')

## CatSqlCdcTelemetry\.Measure\(DateTimeOffset\) Method

The lag of every table this instance owns, at [now](CatSqlCdcTelemetry.Measure.DKJC8E4BILP0Z42LG91IUTJX4.md#Cat.Sql.Cdc.CatSqlCdcTelemetry.Measure(System.DateTimeOffset).now 'Cat\.Sql\.Cdc\.CatSqlCdcTelemetry\.Measure\(System\.DateTimeOffset\)\.now')\. A change with a commit time in the future, because the clocks differ, counts as zero\.

```csharp
internal static System.Collections.Generic.IEnumerable<System.Diagnostics.Metrics.Measurement<double>> Measure(System.DateTimeOffset now);
```
#### Parameters

<a name='Cat.Sql.Cdc.CatSqlCdcTelemetry.Measure(System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

#### Returns
[System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Diagnostics\.Metrics\.Measurement&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.metrics.measurement-1 'System\.Diagnostics\.Metrics\.Measurement\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.metrics.measurement-1 'System\.Diagnostics\.Metrics\.Measurement\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')