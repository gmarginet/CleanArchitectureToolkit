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
  
##### >> [Cat\.Outbox\.EFCore Assembly](index.md 'index') >> [Cat\.Outbox\.EFCore Namespace](Cat.Outbox.EFCore.md 'Cat\.Outbox\.EFCore') >> [OutboxCreatedAt Class](OutboxCreatedAt.md 'Cat\.Outbox\.EFCore\.OutboxCreatedAt')

## OutboxCreatedAt\.Next\(DateTimeOffset\) Method

Returns [now](OutboxCreatedAt.Next.PLWLH992T2H3ESK7TC0YDIJV3.md#Cat.Outbox.EFCore.OutboxCreatedAt.Next(System.DateTimeOffset).now 'Cat\.Outbox\.EFCore\.OutboxCreatedAt\.Next\(System\.DateTimeOffset\)\.now') cut to a whole microsecond in UTC, or one microsecond after the last time it returned when that is later\.

```csharp
public static System.DateTimeOffset Next(System.DateTimeOffset now);
```
#### Parameters

<a name='Cat.Outbox.EFCore.OutboxCreatedAt.Next(System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time of the clock\.

#### Returns
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')  
The time for the new row\.