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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.OUTBOX](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Outbox\.EFCore Assembly](index.md 'index') >> [Cat\.Outbox\.EFCore Namespace](Cat.Outbox.EFCore.md 'Cat\.Outbox\.EFCore')

## OutboxCreatedAt Class

Hands out the [CreatedAt](CatOutboxMessage.CreatedAt.md 'Cat\.Outbox\.EFCore\.CatOutboxMessage\.CreatedAt') of new outbox rows, always later than the one before in this process\.
The sender sends the rows of one entity and session in the order of that time\. Two rows that one request adds right after each
other could otherwise get the same time, and then their order would be left to chance\.

```csharp
internal static class OutboxCreatedAt
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OutboxCreatedAt

| Fields | |
| :--- | :--- |
| [TicksPerMicrosecond](OutboxCreatedAt.TicksPerMicrosecond.md 'Cat\.Outbox\.EFCore\.OutboxCreatedAt\.TicksPerMicrosecond') | |
| [\_lastTicks](OutboxCreatedAt._lastTicks.md 'Cat\.Outbox\.EFCore\.OutboxCreatedAt\.\_lastTicks') | |

| Methods | |
| :--- | :--- |
| [Next\(DateTimeOffset\)](OutboxCreatedAt.Next.PLWLH992T2H3ESK7TC0YDIJV3.md 'Cat\.Outbox\.EFCore\.OutboxCreatedAt\.Next\(System\.DateTimeOffset\)') | Returns [now](OutboxCreatedAt.Next.PLWLH992T2H3ESK7TC0YDIJV3.md#Cat.Outbox.EFCore.OutboxCreatedAt.Next(System.DateTimeOffset).now 'Cat\.Outbox\.EFCore\.OutboxCreatedAt\.Next\(System\.DateTimeOffset\)\.now') cut to a whole microsecond in UTC, or one microsecond after the last time it returned when that is later\. |
