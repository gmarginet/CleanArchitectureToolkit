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
  
##### >> [Cat\.Dapper Assembly](index.md 'index') >> [Cat\.Dapper Namespace](Cat.Dapper.md 'Cat\.Dapper')

## SqlText Class

Reads SQL text far enough to tell code apart from quotes and comments\.

```csharp
internal static class SqlText
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SqlText

| Methods | |
| :--- | :--- |
| [At\(string, int\)](SqlText.At.OTYWOCLLSNQKRT31Z60SDDJL2.md 'Cat\.Dapper\.SqlText\.At\(string, int\)') | |
| [EndOfBlockComment\(string, int, SqlDialect\)](SqlText.EndOfBlockComment.4B89BR1AIUQ4D3UO93I06IPL2.md 'Cat\.Dapper\.SqlText\.EndOfBlockComment\(string, int, Cat\.Dapper\.SqlDialect\)') | |
| [EndOfDollarQuote\(string, int\)](SqlText.EndOfDollarQuote.6MUDCTLEJC1QNLXPV9KBTHI71.md 'Cat\.Dapper\.SqlText\.EndOfDollarQuote\(string, int\)') | |
| [EndOfLine\(string, int, SqlDialect\)](SqlText.EndOfLine.IQ7BJSOHDEOVHHO9UBG32QUF.md 'Cat\.Dapper\.SqlText\.EndOfLine\(string, int, Cat\.Dapper\.SqlDialect\)') | |
| [EndOfQuote\(string, int, char, bool\)](SqlText.EndOfQuote.LI37LQJT8LRD19XMPVISRR7I4.md 'Cat\.Dapper\.SqlText\.EndOfQuote\(string, int, char, bool\)') | |
| [IsWordCharacter\(char\)](SqlText.IsWordCharacter.HLPUVZESO1JM0EBY2VVMQ4ER3.md 'Cat\.Dapper\.SqlText\.IsWordCharacter\(char\)') | |
| [StartsLineComment\(string, int, SqlDialect\)](SqlText.StartsLineComment.NMAXJL3YNNV59WAVR73WLXXP2.md 'Cat\.Dapper\.SqlText\.StartsLineComment\(string, int, Cat\.Dapper\.SqlDialect\)') | |
| [TrimStatementEnd\(string, SqlDialect\)](SqlText.TrimStatementEnd.9BHZLJDBYPHG1SITA21QQEGGE.md 'Cat\.Dapper\.SqlText\.TrimStatementEnd\(string, Cat\.Dapper\.SqlDialect\)') | Removes the semicolons, comments and white space at the end of a statement, so it can be wrapped or extended\. Everything before the last piece of code stays as it is\. A text with a quote or a block comment that never closes comes back unchanged, so the database reports the mistake\. |
| [UsesBackslash\(string, int, SqlDialect\)](SqlText.UsesBackslash.WN7QKYCSP5GP247BH058AD907.md 'Cat\.Dapper\.SqlText\.UsesBackslash\(string, int, Cat\.Dapper\.SqlDialect\)') | |
