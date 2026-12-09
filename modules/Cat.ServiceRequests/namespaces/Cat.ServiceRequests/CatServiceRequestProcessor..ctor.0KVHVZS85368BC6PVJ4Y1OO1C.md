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
  
##### >> [Cat\.ServiceRequests Assembly](index.md 'index') >> [Cat\.ServiceRequests Namespace](Cat.ServiceRequests.md 'Cat\.ServiceRequests') >> [CatServiceRequestProcessor Class](CatServiceRequestProcessor.md 'Cat\.ServiceRequests\.CatServiceRequestProcessor')

## CatServiceRequestProcessor\(IServiceProvider, ICatDecoratorFactory, CatValidationDecoratorCheck\) Constructor

Creates the processor\.

```csharp
public CatServiceRequestProcessor(System.IServiceProvider serviceProvider, Cat.Decorators.Abstractions.ICatDecoratorFactory decoratorFactory, Cat.ServiceRequests.CatValidationDecoratorCheck validationCheck);
```
#### Parameters

<a name='Cat.ServiceRequests.CatServiceRequestProcessor.CatServiceRequestProcessor(System.IServiceProvider,Cat.Decorators.Abstractions.ICatDecoratorFactory,Cat.ServiceRequests.CatValidationDecoratorCheck).serviceProvider'></a>

`serviceProvider` [System\.IServiceProvider](https://learn.microsoft.com/en-us/dotnet/api/system.iserviceprovider 'System\.IServiceProvider')

Used to open a scope for each request\.

<a name='Cat.ServiceRequests.CatServiceRequestProcessor.CatServiceRequestProcessor(System.IServiceProvider,Cat.Decorators.Abstractions.ICatDecoratorFactory,Cat.ServiceRequests.CatValidationDecoratorCheck).decoratorFactory'></a>

`decoratorFactory` [ICatDecoratorFactory](../../../Cat.Decorators/namespaces/Cat.Decorators.Abstractions/ICatDecoratorFactory.md 'Cat\.Decorators\.Abstractions\.ICatDecoratorFactory')

Builds the handler together with its registered decorators\.

<a name='Cat.ServiceRequests.CatServiceRequestProcessor.CatServiceRequestProcessor(System.IServiceProvider,Cat.Decorators.Abstractions.ICatDecoratorFactory,Cat.ServiceRequests.CatValidationDecoratorCheck).validationCheck'></a>

`validationCheck` [CatValidationDecoratorCheck](CatValidationDecoratorCheck.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck')

Warns once per request type that has a validator and no validation decorator\.