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

## CatCdcSettings Class

The settings of the reader\. Bind them from the configuration section `CatSqlCdc`\.

```csharp
public class CatCdcSettings
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatCdcSettings

| Fields | |
| :--- | :--- |
| [ConfigurationSectionName](CatCdcSettings.ConfigurationSectionName.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.ConfigurationSectionName') | The name of the configuration section\. |
| [MaxBatchSize](CatCdcSettings.MaxBatchSize.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.MaxBatchSize') | The largest [BatchSize](CatCdcSettings.BatchSize.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.BatchSize') the module accepts\. |

| Properties | |
| :--- | :--- |
| [BatchSize](CatCdcSettings.BatchSize.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.BatchSize') | The most changes one round reads\. From 1 to [MaxBatchSize](CatCdcSettings.MaxBatchSize.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.MaxBatchSize')\. The default is 1000\. The position is saved after every change\. |
| [ClaimLease](CatCdcSettings.ClaimLease.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.ClaimLease') | How long one instance owns a table after it claimed it\. A running reader renews the claim after every saved change, and at least every half lease, also while it waits to try a change again\. If the reader dies, another instance takes over when the lease has run out\. At least twice [PollInterval](CatCdcSettings.PollInterval.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.PollInterval')\. The default is 30 seconds\. |
| [ConnectionString](CatCdcSettings.ConnectionString.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.ConnectionString') | The connection string of the captured database\. The module keeps its position in this database too\. When it is empty, the module reads the connection string named by [ConnectionStringName](CatCdcSettings.ConnectionStringName.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.ConnectionStringName')\. |
| [ConnectionStringName](CatCdcSettings.ConnectionStringName.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.ConnectionStringName') | The name of a connection string in the section `ConnectionStrings`, such as `inventory`\. It is used when [ConnectionString](CatCdcSettings.ConnectionString.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.ConnectionString') is empty, so a service and Aspire keep the connection string in one place\. |
| [MaxAttempts](CatCdcSettings.MaxAttempts.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.MaxAttempts') | How many times a change is tried before it counts as failing for good\. At least 1\. The default is 10\. See [OnPoisonChange](CatCdcSettings.OnPoisonChange.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.OnPoisonChange') for what happens then\. |
| [MaxRetryDelay](CatCdcSettings.MaxRetryDelay.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.MaxRetryDelay') | The longest wait between two tries of a change\. At least [RetryDelay](CatCdcSettings.RetryDelay.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.RetryDelay')\. The default is 5 minutes\. |
| [OnPoisonChange](CatCdcSettings.OnPoisonChange.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.OnPoisonChange') | What to do with a change that still fails after [MaxAttempts](CatCdcSettings.MaxAttempts.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.MaxAttempts') tries\. The default is [Stop](CatCdcPoisonBehavior.md#Cat.Sql.Cdc.CatCdcPoisonBehavior.Stop 'Cat\.Sql\.Cdc\.CatCdcPoisonBehavior\.Stop')\. |
| [OnRetentionGap](CatCdcSettings.OnRetentionGap.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.OnRetentionGap') | What to do when the position is older than the oldest available change\. The default is [Fail](CatCdcGapBehavior.md#Cat.Sql.Cdc.CatCdcGapBehavior.Fail 'Cat\.Sql\.Cdc\.CatCdcGapBehavior\.Fail')\. |
| [PollInterval](CatCdcSettings.PollInterval.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.PollInterval') | How long the reader waits after a poll that found nothing\. Longer than zero\. The default is 1 second\. |
| [RetryDelay](CatCdcSettings.RetryDelay.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.RetryDelay') | The wait after the first failed try of a change\. It doubles with every try, up to [MaxRetryDelay](CatCdcSettings.MaxRetryDelay.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.MaxRetryDelay')\. Longer than zero\. The default is 1 second\. |
| [Schema](CatCdcSettings.Schema.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.Schema') | The schema in the captured database that holds the position table\. The default is `catcdc`\. |
| [Source](CatCdcSettings.Source.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.Source') | Where the change comes from, such as the name of the service\. It goes into [Source](../../../Cat.Sql.Cdc/namespaces/Cat.Sql.Cdc.Abstractions/CatChange.Source.md 'Cat\.Sql\.Cdc\.Abstractions\.CatChange\.Source')\. Empty means the name of the captured database\. |
| [StartAt](CatCdcSettings.StartAt.md 'Cat\.Sql\.Cdc\.CatCdcSettings\.StartAt') | Where a table without a saved position starts\. The default is [Oldest](CatCdcStartAt.md#Cat.Sql.Cdc.CatCdcStartAt.Oldest 'Cat\.Sql\.Cdc\.CatCdcStartAt\.Oldest')\. It only counts on the first start of a table, so a restart or a deploy never skips a change\. |

| Methods | |
| :--- | :--- |
| [Validate\(\)](CatCdcSettings.Validate().md 'Cat\.Sql\.Cdc\.CatCdcSettings\.Validate\(\)') | Checks the settings, so a value that breaks the reader stops the host at startup\. |
