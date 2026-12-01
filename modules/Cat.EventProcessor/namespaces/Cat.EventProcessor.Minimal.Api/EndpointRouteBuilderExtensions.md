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
  
##### >> [Cat\.EventProcessor\.Minimal\.Api Assembly](index.md 'index') >> [Cat\.EventProcessor\.Minimal\.Api\.Extensions Namespace](Cat.EventProcessor.Minimal.Api.Extensions.md 'Cat\.EventProcessor\.Minimal\.Api\.Extensions')

## EndpointRouteBuilderExtensions Class

Maps the development endpoint of the event processor\.

```csharp
public static class EndpointRouteBuilderExtensions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → EndpointRouteBuilderExtensions

| Fields | |
| :--- | :--- |
| [DevDocumentName](EndpointRouteBuilderExtensions.DevDocumentName.md 'Cat\.EventProcessor\.Minimal\.Api\.Extensions\.EndpointRouteBuilderExtensions\.DevDocumentName') | The OpenAPI group name of the development endpoints\. |

| Methods | |
| :--- | :--- |
| [CreateMessage\(string, string\)](EndpointRouteBuilderExtensions.CreateMessage.WXITXLDV6NOJFYLGUKQWZ2ZO6.md 'Cat\.EventProcessor\.Minimal\.Api\.Extensions\.EndpointRouteBuilderExtensions\.CreateMessage\(string, string\)') | Builds the incoming message of a development request\. A real message carries the token of its sender in the `Authorization` property, so the `Authorization` header of the request goes into that property\. Without the header the message has no token\. |
| [MapCatEventProcessor\(this IEndpointRouteBuilder\)](EndpointRouteBuilderExtensions.MapCatEventProcessor.EUU1LTX4EQ7UK7B8J4AR190FD.md 'Cat\.EventProcessor\.Minimal\.Api\.Extensions\.EndpointRouteBuilderExtensions\.MapCatEventProcessor\(this Microsoft\.AspNetCore\.Routing\.IEndpointRouteBuilder\)') | Maps `GET /dev/event-processor`, which lists the declared message types, and `POST /dev/event-processor/{messageType}`, which takes the JSON of a message and runs it through the same pipeline as a real message\. `{messageType}` is the class name of the message type, or its [ConfigurationName](../../../Cat.EventProcessor/namespaces/Cat.EventProcessor.Abstractions/CatReceiveOptions.ConfigurationName.md 'Cat\.EventProcessor\.Abstractions\.CatReceiveOptions\.ConfigurationName'), in any casing\. The endpoints exist only in the Development environment\. In any other environment nothing is mapped\. The result says what the broker would do with the message, but nothing is settled, because there is no real message\. The `Authorization` header of the request becomes the token of the message, so a message type with an authorization rule can be tried with the same token as the API\. Without the header the message has no token\. The group has the OpenAPI group name `dev`, so the endpoints are not in the default OpenAPI document and no generated client gets them\. To see them in an API explorer, add a document with `AddOpenApi("dev")` and map it\. |
