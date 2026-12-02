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

## CatOutboxLease Class

The lease of the outbox sender, as one row of the table `CatOutboxLease`\.
Only the instance that holds the lease sends, so in normal work several instances of a service do not send the same row\.
A row can still go twice after a crash, or when one send takes longer than the lease, so the receiver handles a message more than once\.

```csharp
public class CatOutboxLease
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatOutboxLease

| Fields | |
| :--- | :--- |
| [HolderMaxLength](CatOutboxLease.HolderMaxLength.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.HolderMaxLength') | The most characters of [Holder](CatOutboxLease.Holder.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.Holder')\. |
| [NameMaxLength](CatOutboxLease.NameMaxLength.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.NameMaxLength') | The most characters of [Name](CatOutboxLease.Name.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.Name')\. |
| [SenderLeaseName](CatOutboxLease.SenderLeaseName.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.SenderLeaseName') | The name of the row that the sender uses\. |

| Properties | |
| :--- | :--- |
| [ExpiresAt](CatOutboxLease.ExpiresAt.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.ExpiresAt') | When the lease runs out, unless the holder renews it\. |
| [Holder](CatOutboxLease.Holder.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.Holder') | The sender that holds the lease\. |
| [Name](CatOutboxLease.Name.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.Name') | The name of the lease\. The sender uses [SenderLeaseName](CatOutboxLease.SenderLeaseName.md 'Cat\.Outbox\.EFCore\.CatOutboxLease\.SenderLeaseName')\. |
