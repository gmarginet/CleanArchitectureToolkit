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

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[CAT.SERVICEREQUESTS](../../README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>

# Code Reference  
  
##### >> [Cat\.ServiceRequests Assembly](index.md 'index') >> [Cat\.ServiceRequests Namespace](Cat.ServiceRequests.md 'Cat\.ServiceRequests')

## CatValidationDecoratorCheck Class

Warns once per request type when a validator is registered for it and no validation decorator runs before the handler\.
`Cat.ServiceRequests` does not reference `Cat.Validators` or the validation decorator, so the check finds both by type name\.
A unit test pins the two names\.

```csharp
internal sealed class CatValidationDecoratorCheck
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CatValidationDecoratorCheck

| Constructors | |
| :--- | :--- |
| [CatValidationDecoratorCheck\(ILogger&lt;CatValidationDecoratorCheck&gt;\)](CatValidationDecoratorCheck..ctor.N50ITLFCSWXTCZSHL1UA11KOB.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.CatValidationDecoratorCheck\(Microsoft\.Extensions\.Logging\.ILogger\<Cat\.ServiceRequests\.CatValidationDecoratorCheck\>\)') | Creates the check\. |

| Fields | |
| :--- | :--- |
| [DecoratorTypeName](CatValidationDecoratorCheck.DecoratorTypeName.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.DecoratorTypeName') | The full name of the class that holds the validation decorators\. |
| [FieldFlags](CatValidationDecoratorCheck.FieldFlags.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.FieldFlags') | |
| [ValidatorTypeName](CatValidationDecoratorCheck.ValidatorTypeName.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.ValidatorTypeName') | The full name of `ICatValidator<TModel>` of `Cat.Validators.Abstractions`\. |
| [\_checked](CatValidationDecoratorCheck._checked.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.\_checked') | |
| [\_logger](CatValidationDecoratorCheck._logger.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.\_logger') | |

| Methods | |
| :--- | :--- |
| [CheckOnce\(IServiceProvider, Type, Type, object\)](CatValidationDecoratorCheck.CheckOnce.V6IVUU2YGQESXSLFQ8T6Q0GJ1.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.CheckOnce\(System\.IServiceProvider, System\.Type, System\.Type, object\)') | Checks a request type the first time it is handled\. |
| [FindInner\(object, Type\)](CatValidationDecoratorCheck.FindInner.5IQ9J1Z18A5VVQXOJC7CB6YF5.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.FindInner\(object, System\.Type\)') | |
| [FindValidatorType\(\)](CatValidationDecoratorCheck.FindValidatorType().md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.FindValidatorType\(\)') | |
| [HasValidationDecorator\(object, Type\)](CatValidationDecoratorCheck.HasValidationDecorator.T6GW8VI2LJPK0EOKWQHJYOSM9.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.HasValidationDecorator\(object, System\.Type\)') | |
| [HasValidator\(IServiceProvider, Type\)](CatValidationDecoratorCheck.HasValidator.GAI7P3YSS98ER9NGZ05DRUKV9.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck\.HasValidator\(System\.IServiceProvider, System\.Type\)') | |
