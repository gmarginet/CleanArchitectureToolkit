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
| [EndOfPiece\(string, int, SqlDialect, bool\)](SqlText.EndOfPiece.1X239CJXJX390ZYL6ZSOGQDR1.md 'Cat\.Dapper\.SqlText\.EndOfPiece\(string, int, Cat\.Dapper\.SqlDialect, bool\)') | |
| [EndOfQuote\(string, int, char, bool\)](SqlText.EndOfQuote.LI37LQJT8LRD19XMPVISRR7I4.md 'Cat\.Dapper\.SqlText\.EndOfQuote\(string, int, char, bool\)') | |
| [IsWordCharacter\(char\)](SqlText.IsWordCharacter.HLPUVZESO1JM0EBY2VVMQ4ER3.md 'Cat\.Dapper\.SqlText\.IsWordCharacter\(char\)') | |
| [NextCode\(string, int, SqlDialect\)](SqlText.NextCode.35ZP433GRV60ELMGMN8D9HE01.md 'Cat\.Dapper\.SqlText\.NextCode\(string, int, Cat\.Dapper\.SqlDialect\)') | |
| [SkipSearchAndCycle\(string, Piece, SqlDialect\)](SqlText.SkipSearchAndCycle.Z752DG8RUHDN7TCYJKWQMRGY2.md 'Cat\.Dapper\.SqlText\.SkipSearchAndCycle\(string, Cat\.Dapper\.SqlText\.Piece, Cat\.Dapper\.SqlDialect\)') | |
| [SplitWith\(string, SqlDialect\)](SqlText.SplitWith.2KK2J4MVLX2ARMXOYL1TSAPW3.md 'Cat\.Dapper\.SqlText\.SplitWith\(string, Cat\.Dapper\.SqlDialect\)') | Splits a statement that starts with `WITH` into the named queries and the query behind them, so a helper can put the named queries in front of a query of its own\. The statement must be trimmed with [TrimStatementEnd\(string, SqlDialect\)](SqlText.TrimStatementEnd.9BHZLJDBYPHG1SITA21QQEGGE.md 'Cat\.Dapper\.SqlText\.TrimStatementEnd\(string, Cat\.Dapper\.SqlDialect\)') first\. A statement that does not start with `WITH`, or that has no query behind the named queries, comes back with an empty first part, so the database reports the mistake\. |
| [StartsLineComment\(string, int, SqlDialect\)](SqlText.StartsLineComment.NMAXJL3YNNV59WAVR73WLXXP2.md 'Cat\.Dapper\.SqlText\.StartsLineComment\(string, int, Cat\.Dapper\.SqlDialect\)') | |
| [TrimStatementEnd\(string, SqlDialect\)](SqlText.TrimStatementEnd.9BHZLJDBYPHG1SITA21QQEGGE.md 'Cat\.Dapper\.SqlText\.TrimStatementEnd\(string, Cat\.Dapper\.SqlDialect\)') | Removes the semicolons, comments and white space at the end of a statement, so it can be wrapped or extended\. Everything before the last piece of code stays as it is\. A text with a quote or a block comment that never closes comes back unchanged, so the database reports the mistake\. |
| [UsesBackslash\(string, int, SqlDialect\)](SqlText.UsesBackslash.WN7QKYCSP5GP247BH058AD907.md 'Cat\.Dapper\.SqlText\.UsesBackslash\(string, int, Cat\.Dapper\.SqlDialect\)') | |
| [Writes\(string, Piece, Piece, bool\)](SqlText.Writes.IH2JOUHHDZ8V361IAC2A85W4F.md 'Cat\.Dapper\.SqlText\.Writes\(string, Cat\.Dapper\.SqlText\.Piece, Cat\.Dapper\.SqlText\.Piece, bool\)') | |
