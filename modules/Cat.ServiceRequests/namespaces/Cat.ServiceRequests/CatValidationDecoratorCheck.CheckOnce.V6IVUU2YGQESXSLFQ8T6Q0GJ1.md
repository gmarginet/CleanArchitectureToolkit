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
  
##### >> [Cat\.ServiceRequests Assembly](index.md 'index') >> [Cat\.ServiceRequests Namespace](Cat.ServiceRequests.md 'Cat\.ServiceRequests') >> [CatValidationDecoratorCheck Class](CatValidationDecoratorCheck.md 'Cat\.ServiceRequests\.CatValidationDecoratorCheck')

## CatValidationDecoratorCheck\.CheckOnce\(IServiceProvider, Type, Type, object\) Method

Checks a request type the first time it is handled\.

```csharp
public void CheckOnce(System.IServiceProvider provider, System.Type requestType, System.Type handlerType, object decoratedHandler);
```
#### Parameters

<a name='Cat.ServiceRequests.CatValidationDecoratorCheck.CheckOnce(System.IServiceProvider,System.Type,System.Type,object).provider'></a>

`provider` [System\.IServiceProvider](https://learn.microsoft.com/en-us/dotnet/api/system.iserviceprovider 'System\.IServiceProvider')

The scope that resolved the handler\. It holds the validators\.

<a name='Cat.ServiceRequests.CatValidationDecoratorCheck.CheckOnce(System.IServiceProvider,System.Type,System.Type,object).requestType'></a>

`requestType` [System\.Type](https://learn.microsoft.com/en-us/dotnet/api/system.type 'System\.Type')

The type of the request\.

<a name='Cat.ServiceRequests.CatValidationDecoratorCheck.CheckOnce(System.IServiceProvider,System.Type,System.Type,object).handlerType'></a>

`handlerType` [System\.Type](https://learn.microsoft.com/en-us/dotnet/api/system.type 'System\.Type')

The handler interface that was resolved, such as `ICatServiceRequestHandler<TRequest>`\.

<a name='Cat.ServiceRequests.CatValidationDecoratorCheck.CheckOnce(System.IServiceProvider,System.Type,System.Type,object).decoratedHandler'></a>

`decoratedHandler` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The handler with its decorators\.