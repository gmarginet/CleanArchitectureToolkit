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

## CatCdcHealthCheck Class

```csharp
internal sealed class CatCdcHealthCheck : Microsoft.Extensions.Diagnostics.HealthChecks.IHealthCheck
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatCdcHealthCheck

Implements [Microsoft\.Extensions\.Diagnostics\.HealthChecks\.IHealthCheck](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.diagnostics.healthchecks.ihealthcheck 'Microsoft\.Extensions\.Diagnostics\.HealthChecks\.IHealthCheck')

| Constructors | |
| :--- | :--- |
| [CatCdcHealthCheck\(CatCdcStatus\)](CatCdcHealthCheck..ctor.OBXKRYLEUB3T8A80WJWJM2UQ5.md 'Cat\.Sql\.Cdc\.CatCdcHealthCheck\.CatCdcHealthCheck\(Cat\.Sql\.Cdc\.CatCdcStatus\)') | |

| Fields | |
| :--- | :--- |
| [\_status](CatCdcHealthCheck._status.md 'Cat\.Sql\.Cdc\.CatCdcHealthCheck\.\_status') | |

| Methods | |
| :--- | :--- |
| [CheckHealthAsync\(HealthCheckContext, CancellationToken\)](CatCdcHealthCheck.CheckHealthAsync.RPNYY3SHVKXK2UPJ7AFE4LCFD.md 'Cat\.Sql\.Cdc\.CatCdcHealthCheck\.CheckHealthAsync\(Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthCheckContext, System\.Threading\.CancellationToken\)') | |
| [Failure\(HealthCheckContext, string\)](CatCdcHealthCheck.Failure.LJJP6ORNIC369514E00KZFD01.md 'Cat\.Sql\.Cdc\.CatCdcHealthCheck\.Failure\(Microsoft\.Extensions\.Diagnostics\.HealthChecks\.HealthCheckContext, string\)') | Gives a real failure the status of the registration\. |
