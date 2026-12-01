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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.EVENTPROCESSOR](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.EventProcessor Assembly](index.md 'index') >> [Cat\.EventProcessor Namespace](Cat.EventProcessor.md 'Cat\.EventProcessor') >> [CatFailureTable Class](CatFailureTable.md 'Cat\.EventProcessor\.CatFailureTable')

## CatFailureTable\.FindOverride\(CatReceiveOptions, string\) Method

Finds the override of a response type, in any casing\. It searches the keys itself, because the dictionary can come
from code with a comparer that respects the casing, while the keys of the configuration ignore it\.

```csharp
private static System.Nullable<Cat.EventProcessor.Abstractions.CatSettlement> FindOverride(Cat.EventProcessor.Abstractions.CatReceiveOptions options, string responseTypeName);
```
#### Parameters

<a name='Cat.EventProcessor.CatFailureTable.FindOverride(Cat.EventProcessor.Abstractions.CatReceiveOptions,string).options'></a>

`options` [CatReceiveOptions](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveOptions.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions')

<a name='Cat.EventProcessor.CatFailureTable.FindOverride(Cat.EventProcessor.Abstractions.CatReceiveOptions,string).responseTypeName'></a>

`responseTypeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[CatSettlement](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatSettlement.md 'Cat\.EventProcessor\.Abstractions\.CatSettlement')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')