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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SAGAS](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Sagas Assembly](index.md 'index') >> [Cat\.Sagas Namespace](Cat.Sagas.md 'Cat\.Sagas')

## CatSagaTypeNames Class

Writes and reads the type names that an instance stores\. A name has no assembly version, so a new build or a rollback still reads it\.

```csharp
internal static class CatSagaTypeNames
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatSagaTypeNames

| Methods | |
| :--- | :--- |
| [Find\(string, bool\)](CatSagaTypeNames.Find.1LR4V7X3QQ0P3M9PSA8ZF1IH.md 'Cat\.Sagas\.CatSagaTypeNames\.Find\(string, bool\)') | Finds a type by a stored name\. It reads the short form and the old assembly qualified form, and ignores the version in it\. |
| [LoadByName\(AssemblyName\)](CatSagaTypeNames.LoadByName.7XR41UKLFD8TGMJGOI6K5AHM9.md 'Cat\.Sagas\.CatSagaTypeNames\.LoadByName\(System\.Reflection\.AssemblyName\)') | |
| [Of\(Type\)](CatSagaTypeNames.Of.8OX7RMGAIMHDMHM5POH4BBTGA.md 'Cat\.Sagas\.CatSagaTypeNames\.Of\(System\.Type\)') | The full name of the type and the name of its assembly, such as `Orders.Messages.PaymentTaken, Orders.Core`\. |
