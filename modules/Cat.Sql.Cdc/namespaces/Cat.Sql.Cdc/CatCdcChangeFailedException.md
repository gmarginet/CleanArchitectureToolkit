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

## CatCdcChangeFailedException Class

One change could not be mapped or sent\. The reader stays on it and tries it again after [RetryAfter](CatCdcChangeFailedException.RetryAfter.md 'Cat\.Sql\.Cdc\.CatCdcChangeFailedException\.RetryAfter')\.

```csharp
internal sealed class CatCdcChangeFailedException : System.Exception
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception') → CatCdcChangeFailedException

| Constructors | |
| :--- | :--- |
| [CatCdcChangeFailedException\(string, CatChange, int, bool, TimeSpan, Exception\)](CatCdcChangeFailedException..ctor.NOPPZLQ5TGOMU696RRWU06KNE.md 'Cat\.Sql\.Cdc\.CatCdcChangeFailedException\.CatCdcChangeFailedException\(string, Cat\.Sql\.Cdc\.Abstractions\.CatChange, int, bool, System\.TimeSpan, System\.Exception\)') | |

| Properties | |
| :--- | :--- |
| [Attempts](CatCdcChangeFailedException.Attempts.md 'Cat\.Sql\.Cdc\.CatCdcChangeFailedException\.Attempts') | How many times the change failed in a row\. |
| [Change](CatCdcChangeFailedException.Change.md 'Cat\.Sql\.Cdc\.CatCdcChangeFailedException\.Change') | The change that failed\. |
| [GivenUp](CatCdcChangeFailedException.GivenUp.md 'Cat\.Sql\.Cdc\.CatCdcChangeFailedException\.GivenUp') | The change reached [MaxAttempts](CatCdcSettings.MaxAttempts.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.MaxAttempts'), so the health check reports a failure for the table\. |
| [RetryAfter](CatCdcChangeFailedException.RetryAfter.md 'Cat\.Sql\.Cdc\.CatCdcChangeFailedException\.RetryAfter') | How long to wait before the next try\. |
