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
  
##### >> [Cat\.Scheduling Assembly](index.md 'index') >> [Cat\.Scheduling Namespace](Cat.Scheduling.md 'Cat\.Scheduling')

## JobRegistry Class

Default [ICatJobRegistry](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRegistry.md 'Cat\.Scheduling\.Abstractions\.ICatJobRegistry')\. Every call of `AddCatScheduling` adds its jobs to the same registry\.

```csharp
internal sealed class JobRegistry : Cat.Scheduling.Abstractions.ICatJobRegistry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → JobRegistry

Implements [ICatJobRegistry](../../../Cat.Scheduling/namespaces/Cat.Scheduling.Abstractions/ICatJobRegistry.md 'Cat\.Scheduling\.Abstractions\.ICatJobRegistry')

| Fields | |
| :--- | :--- |
| [\_jobs](JobRegistry._jobs.md 'Cat\.Scheduling\.JobRegistry\.\_jobs') | |

| Properties | |
| :--- | :--- |
| [Jobs](JobRegistry.Jobs.md 'Cat\.Scheduling\.JobRegistry\.Jobs') | Every declared job\. |

| Methods | |
| :--- | :--- |
| [Add\(IEnumerable&lt;CatJobRegistration&gt;\)](JobRegistry.Add.5Z0UBEV9NC9H3DDSQANWM18D.md 'Cat\.Scheduling\.JobRegistry\.Add\(System\.Collections\.Generic\.IEnumerable\<Cat\.Scheduling\.Abstractions\.CatJobRegistration\>\)') | Adds the jobs of one call of `AddCatScheduling`\. |
