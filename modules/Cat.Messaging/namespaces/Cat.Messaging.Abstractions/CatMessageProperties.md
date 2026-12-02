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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.MESSAGING](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.Messaging\.Abstractions Assembly](index.md 'index') >> [Cat\.Messaging\.Abstractions Namespace](Cat.Messaging.Abstractions.md 'Cat\.Messaging\.Abstractions')

## CatMessageProperties Class

The names of the properties that the toolkit puts on a message\.

```csharp
public static class CatMessageProperties
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatMessageProperties

| Fields | |
| :--- | :--- |
| [Authorization](CatMessageProperties.Authorization.md 'Cat\.Messaging\.Abstractions\.CatMessageProperties\.Authorization') | The property with the token of the sender\. The value is `Bearer`, a space and the token, as in HTTP\. |
| [Culture](CatMessageProperties.Culture.md 'Cat\.Messaging\.Abstractions\.CatMessageProperties\.Culture') | The property with the formatting culture of the sender, for numbers and dates, as a culture name such as `nl-BE`\. The sender takes it from `CultureInfo.CurrentCulture`, as \.NET names it\. A message without it comes from a sender on the invariant culture\. Before `v1.0.0` it held `CultureInfo.CurrentUICulture`, and a message of such a sender has no [UICulture](CatMessageProperties.UICulture.md 'Cat\.Messaging\.Abstractions\.CatMessageProperties\.UICulture')\. |
| [UICulture](CatMessageProperties.UICulture.md 'Cat\.Messaging\.Abstractions\.CatMessageProperties\.UICulture') | The property with the language of the sender, as a culture name such as `en`\. The sender takes it from `CultureInfo.CurrentUICulture`, as \.NET names it\. A message without it comes from a sender on the invariant culture, or from a sender before `v1.0.0`, whose [Culture](CatMessageProperties.Culture.md 'Cat\.Messaging\.Abstractions\.CatMessageProperties\.Culture') holds the language\. |
