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
  
##### >> [Cat\.Outbox Assembly](index.md 'index') >> [Cat\.Outbox Namespace](Cat.Outbox.md 'Cat\.Outbox') >> [OutboxSender Class](OutboxSender.md 'Cat\.Outbox\.OutboxSender')

## OutboxSender\.RecordPendingAge\(IReadOnlyList\<CatOutboxItem\>, CatOutboxOptions\) Method

Updates the gauge `cat.outbox.pending.age` with the oldest row read in this round or still trying\.
A row that tries again is forgotten when it was not read well after its next try, such as a row that somebody deleted\.

```csharp
private void RecordPendingAge(System.Collections.Generic.IReadOnlyList<Cat.Outbox.Abstractions.CatOutboxItem> pending, Cat.Outbox.CatOutboxOptions options);
```
#### Parameters

<a name='Cat.Outbox.OutboxSender.RecordPendingAge(System.Collections.Generic.IReadOnlyList_Cat.Outbox.Abstractions.CatOutboxItem_,Cat.Outbox.CatOutboxOptions).pending'></a>

`pending` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[CatOutboxItem](../../../Cat.Outbox/namespaces/Cat.Outbox.Abstractions/CatOutboxItem.md 'Cat\.Outbox\.Abstractions\.CatOutboxItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The rows read in this round\.

<a name='Cat.Outbox.OutboxSender.RecordPendingAge(System.Collections.Generic.IReadOnlyList_Cat.Outbox.Abstractions.CatOutboxItem_,Cat.Outbox.CatOutboxOptions).options'></a>

`options` [CatOutboxOptions](CatOutboxOptions.md 'Cat\.Outbox\.CatOutboxOptions')

The settings of the outbox\.