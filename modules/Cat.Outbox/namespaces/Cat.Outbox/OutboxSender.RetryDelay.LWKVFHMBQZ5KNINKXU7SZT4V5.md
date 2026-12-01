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

## OutboxSender\.RetryDelay\(int, CatOutboxOptions\) Method

Gets the wait before the next try, after the given number of failed tries\.
It starts at the poll interval and doubles after every try, up to [MaxRetryDelay](CatOutboxOptions.MaxRetryDelay.md 'Cat\.Outbox\.CatOutboxOptions\.MaxRetryDelay')\.

```csharp
internal static System.TimeSpan RetryDelay(int attemptCount, Cat.Outbox.CatOutboxOptions options);
```
#### Parameters

<a name='Cat.Outbox.OutboxSender.RetryDelay(int,Cat.Outbox.CatOutboxOptions).attemptCount'></a>

`attemptCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of failed tries, at least 1\.

<a name='Cat.Outbox.OutboxSender.RetryDelay(int,Cat.Outbox.CatOutboxOptions).options'></a>

`options` [CatOutboxOptions](CatOutboxOptions.md 'Cat\.Outbox\.CatOutboxOptions')

The settings of the outbox\.

#### Returns
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')  
The wait\.