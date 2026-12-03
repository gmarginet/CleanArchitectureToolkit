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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SCHEDULING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Scheduling\.EFCore Assembly](index.md 'index') >> [Cat\.Scheduling\.EFCore\.Extensions Namespace](Cat.Scheduling.EFCore.Extensions.md 'Cat\.Scheduling\.EFCore\.Extensions')

## ServiceCollectionExtensions Class

Registration helpers for the EF Core claim store\.

```csharp
public static class ServiceCollectionExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ServiceCollectionExtensions

| Methods | |
| :--- | :--- |
| [AddCatSchedulingEFCore&lt;TDbContext&gt;\(this IServiceCollection\)](ServiceCollectionExtensions.AddCatSchedulingEFCore.U5AWW2ZS0CHKQ68967OCWFCG3.md 'Cat\.Scheduling\.EFCore\.Extensions\.ServiceCollectionExtensions\.AddCatSchedulingEFCore\<TDbContext\>\(this Microsoft\.Extensions\.DependencyInjection\.IServiceCollection\)') | Registers the claim store on the given context, as [ICatJobClaimStore](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobClaimStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobClaimStore') and as [ICatJobRunStore](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRunStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore')\. It replaces the store in memory\. Inject [ICatJobRunStore](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRunStore.md 'Cat\.Scheduling\.Abstractions\.ICatJobRunStore') to clean up the table from a job of your own\. The context must call [AddCatScheduling\(this ModelBuilder\)](ModelBuilderExtensions.AddCatScheduling.AIU68307FR4A2EMPKCIBK347A.md 'Cat\.Scheduling\.EFCore\.ModelBuilderExtensions\.AddCatScheduling\(this Microsoft\.EntityFrameworkCore\.ModelBuilder\)') in `OnModelCreating`\. |
