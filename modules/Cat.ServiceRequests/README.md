<!-- region start: Header-->
<!-- Header template: @.claude\skills\cat-internal-create-header\header.template.md, RootPath: ../.. -->
<link href="../../resources/styles/style.css" rel="stylesheet" />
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
            <img src='../../resources/logo/CatLogo.svg' alt='' width='200' style='padding: 15px; float: right; background: #121314; border-radius: 10px'/>
        </td>
    </tr>
    <tr>
        <td colspan='6' markdown='1' style='padding-left: 0; padding-right: 0; padding-top: 15px; padding-bottom: 0; border: none; border-top: 1px dashed #494949; border-bottom: 1px dashed #494949;'>

&#124;&nbsp;&nbsp;&nbsp;[HOME](../../README.md)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[REPO OVERVIEW](../../README.md#repo-overview)&nbsp;&nbsp;&nbsp;&#124;&nbsp;&nbsp;&nbsp;[DEMO](../../demo/README.md)&nbsp;&nbsp;&nbsp;&#124;

</td>
</tr>
</table>
<!-- region end: Header-->

<!-- region start: TemplateSkill-->
<!-- Use the cat-internal-create-module-readme skill to update this readme.-->
<!-- region end: TemplateSkill-->

# Cat.ServiceRequests <!-- omit in toc -->  

<!-- region start: Intro-->
Cat.ServiceRequests gives you one entry point for running application use cases. You describe a use case as a service request, write one handler for it, and hand the request to the processor. The processor finds the handler for you and returns an `ICatResponse`.

Handlers can be wrapped in decorators for cross-cutting work. The module ships three: validation, logging and activity tracing. You switch each one on only when you need it.  
<!-- region end: Intro-->

## Table of contents <!-- omit in toc -->  
- [NuGet packages](#nuget-packages)
- [Namespaces](#namespaces)
- [Dependencies](#dependencies)
- [Usage](#usage)
  - [Register the module](#register-the-module)
  - [Define a request](#define-a-request)
  - [Write a handler](#write-a-handler)
  - [Process a request](#process-a-request)
  - [Upgrade from the current scope processor](#upgrade-from-the-current-scope-processor)
  - [Handle a JSON Patch document](#handle-a-json-patch-document)
  - [Add decorators](#add-decorators)
    - [Validation](#validation)
    - [Logging](#logging)
    - [ActivitySource](#activitysource)
  - [Errors and exceptions](#errors-and-exceptions)

## NuGet packages
<!-- region start: NuGet-->
[![NuGet Version](https://img.shields.io/nuget/vpre/gmarginet.Cat.ServiceRequests)](#nuget-packages)

| Package | Role | Targets | Install | Downloads |
|---------|------|---------|---------|-----------|
| [Cat.ServiceRequests.Abstractions](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Abstractions/) | Contracts | netstandard2.0 | `dotnet add package gmarginet.Cat.ServiceRequests.Abstractions` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.ServiceRequests.Abstractions)](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Abstractions/) |
| [Cat.ServiceRequests](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests/) | Implementation | netstandard2.0 | `dotnet add package gmarginet.Cat.ServiceRequests` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.ServiceRequests)](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests/) |
| [Cat.ServiceRequests.Decorators.ActivitySource](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Decorators.ActivitySource/) | Optional decorator | netstandard2.0 | `dotnet add package gmarginet.Cat.ServiceRequests.Decorators.ActivitySource` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.ServiceRequests.Decorators.ActivitySource)](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Decorators.ActivitySource/) |
| [Cat.ServiceRequests.Decorators.Logging](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Decorators.Logging/) | Optional decorator | netstandard2.0 | `dotnet add package gmarginet.Cat.ServiceRequests.Decorators.Logging` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.ServiceRequests.Decorators.Logging)](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Decorators.Logging/) |
| [Cat.ServiceRequests.Decorators.Validation](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Decorators.Validation/) | Optional decorator | netstandard2.0 | `dotnet add package gmarginet.Cat.ServiceRequests.Decorators.Validation` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.ServiceRequests.Decorators.Validation)](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Decorators.Validation/) |
| [Cat.ServiceRequests.Minimal.Api](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Minimal.Api/) | Optional integration | net10.0, net11.0 | `dotnet add package gmarginet.Cat.ServiceRequests.Minimal.Api` | [![NuGet Downloads](https://img.shields.io/nuget/dt/gmarginet.Cat.ServiceRequests.Minimal.Api)](https://www.nuget.org/packages/gmarginet.Cat.ServiceRequests.Minimal.Api/) |

<!-- region end: NuGet-->

## Namespaces
<!-- region start: Namespaces-->

| Namespace | What it holds |
|-----------|---------------|
| [Cat.ServiceRequests.Abstractions](namespaces/Cat.ServiceRequests.Abstractions/index.md) | Request, handler and processor interfaces. |
| [Cat.ServiceRequests](namespaces/Cat.ServiceRequests/index.md) | The processor and the module registration. |
| [Cat.ServiceRequests.Decorators.ActivitySource](namespaces/Cat.ServiceRequests.Decorators.ActivitySource/index.md) | The activity tracing decorator for handlers. |
| [Cat.ServiceRequests.Decorators.Logging](namespaces/Cat.ServiceRequests.Decorators.Logging/index.md) | The logging decorator for handlers. |
| [Cat.ServiceRequests.Decorators.Validation](namespaces/Cat.ServiceRequests.Decorators.Validation/index.md) | The validation decorator for handlers. |
| [Cat.ServiceRequests.Minimal.Api](namespaces/Cat.ServiceRequests.Minimal.Api/index.md) | The service request for a JSON Patch document. |

<!-- region end: Namespaces-->

## Dependencies
<!-- region start: Dependencies-->

| Module | Why Cat.ServiceRequests needs it |
|--------|---------------------------------|
| [Cat.Responses](../Cat.Responses/README.md) | Handlers return an `ICatResponse`. |
| [Cat.Decorators](../Cat.Decorators/README.md) | Builds the handlers and runs their decorators. |
| [Cat.Validators](../Cat.Validators/README.md) | The validation decorator checks requests with validators. |

<!-- region end: Dependencies-->

## Usage
<!-- region start: Usage-->
### Register the module

Call `AddCatServiceRequestsModule` and pass one type from each assembly that holds handlers. The module scans those assemblies and registers every non-generic handler with a scoped lifetime. It also registers `ICatServiceRequestProcessor`.

The module needs the `Cat.Decorators` module to build its handlers. If you haven't registered `Cat.Decorators` yet, `AddCatServiceRequestsModule` does it for you.

```csharp
using Cat.ServiceRequests.Extensions;

builder.Services.AddCatServiceRequestsModule(typeof(TodoGetRequestHandler));
```

Handlers live in more than one assembly? Pass one type per assembly:

```csharp
builder.Services.AddCatServiceRequestsModule(typeof(TodoGetRequestHandler), typeof(OrderPlaceRequestHandler));
```

### Define a request

A request is a plain type that implements one of two interfaces:

- **`ICatServiceRequest`:** The handler returns a response without a payload.
- **`ICatServiceRequest<TResponse>`:** The handler returns a response with a payload.

```csharp
using Cat.ServiceRequests.Abstractions;

// With a payload
public record TodoGetRequest(int? TodoId) : ICatServiceRequest<TodoModel>;

// Without a payload
public record TodoSaveRequest(TodoModel Todo) : ICatServiceRequest;
```

### Write a handler

Implement the matching handler interface once per request type. Return a response instead of throwing for failures the caller should expect.

With a payload, implement `ICatServiceRequestHandler<TRequest, TResponse>`:

```csharp
using Cat.Responses;
using Cat.Responses.Abstractions;
using Cat.ServiceRequests.Abstractions;

public class TodoGetRequestHandler : ICatServiceRequestHandler<TodoGetRequest, TodoModel>
{
    private readonly ICatQueryProcessor _queryProcessor;

    public TodoGetRequestHandler(ICatQueryProcessor queryProcessor)
    {
        _queryProcessor = queryProcessor;
    }

    public async Task<ICatResponse<TodoModel>> HandleAsync(TodoGetRequest serviceRequest, CancellationToken cancellationToken = default)
    {
        var response = await _queryProcessor.ProcessAsync(serviceRequest.ToQuery(), cancellationToken);

        return response.Cast(x => x.ToModel());
    }
}
```

Without a payload, implement `ICatServiceRequestHandler<TRequest>`:

```csharp
public class TodoSaveRequestHandler : ICatServiceRequestHandler<TodoSaveRequest>
{
    private readonly ICatCommandProcessor _commandProcessor;

    public TodoSaveRequestHandler(ICatCommandProcessor commandProcessor)
    {
        _commandProcessor = commandProcessor;
    }

    public async Task<ICatResponse> HandleAsync(TodoSaveRequest serviceRequest, CancellationToken cancellationToken = default)
    {
        return await _commandProcessor.ProcessAsync(serviceRequest.ToCommand(), cancellationToken);
    }
}
```

A handler passes the failed response of a query or command straight on. Use `Cast` to give it the payload type of the handler.

### Process a request

Inject `ICatServiceRequestProcessor` and pass it the request. Each call opens its own scope, so the handler and its dependencies live only as long as the request.

```csharp
using Cat.ServiceRequests.Abstractions;

public class TodoEndpoints
{
    private readonly ICatServiceRequestProcessor _processor;

    public TodoEndpoints(ICatServiceRequestProcessor processor)
    {
        _processor = processor;
    }

    public async Task<ICatResponse<TodoModel>> GetAsync(int id, CancellationToken cancellationToken)
    {
        return await _processor.ProcessAsync(new TodoGetRequest(id), cancellationToken);
    }

    public async Task<ICatResponse> SaveAsync(TodoModel todo, CancellationToken cancellationToken)
    {
        return await _processor.ProcessAsync(new TodoSaveRequest(todo), cancellationToken);
    }
}
```

Prefer the async methods. The `Process` methods block until the handler finishes, so keep them for places where you can't await.

```csharp
var response = _processor.Process(new TodoGetRequest(id));
```

To expose a request as an HTTP endpoint, see [Cat.Minimal.Api](../Cat.Minimal.Api/README.md).

### Upgrade from the current scope processor

Every request runs in a scope of its own. `ICatCurrentScopeServiceRequestProcessor` is gone. Replace it with `ICatServiceRequestProcessor`, and replace `ProcessInCurrentScopeAsync` with `ProcessAsync`. The receiver of `Cat.EventProcessor` runs a handler through `ICatServiceRequestProcessor`, so a processor of your own that you register only as `ICatServiceRequestProcessor` works with the inbox as it is.

### Handle a JSON Patch document

The `Cat.ServiceRequests.Minimal.Api` package holds `PatchDocumentRequest<TRouteParameters, TModel>`. It is a request that carries a JSON Patch document and the route values that identify the resource. [Cat.Minimal.Api](../Cat.Minimal.Api/README.md#patch-with-a-json-patch-document) maps it with `MapCatPatchDocument`.

The package targets `net10.0` and `net11.0`, because the patch types come from `Microsoft.AspNetCore.JsonPatch.SystemTextJson`.

Write a handler for the request like any other. Apply the patch to the model you loaded, then save it:

```csharp
using Cat.ServiceRequests.Minimal.Api;

public record TodoRouteParameters(int TodoId);

public class TodoPatchRequestHandler : ICatServiceRequestHandler<PatchDocumentRequest<TodoRouteParameters, TodoModel>>
{
    private readonly ITodoStore _todoStore;

    public TodoPatchRequestHandler(ITodoStore todoStore)
    {
        _todoStore = todoStore;
    }

    public async Task<ICatResponse> HandleAsync(PatchDocumentRequest<TodoRouteParameters, TodoModel> serviceRequest, CancellationToken cancellationToken = default)
    {
        var todo = await _todoStore.GetAsync(serviceRequest.RouteParameters.TodoId, cancellationToken);

        if (todo is null)
        {
            return CatResponse.NotFound(CatDemoErrorDefinitions.NotFound.CreateCatError("Todo", serviceRequest.RouteParameters.TodoId));
        }

        serviceRequest.PatchDocument.ApplyTo(todo);
        await _todoStore.SaveAsync(todo, cancellationToken);

        return CatResponse.NoContent();
    }
}
```

### Add decorators

Decorators run through the `Cat.Decorators` module. `AddCatServiceRequestsModule` already registers it, so you don't have to.

Each decorator has its own registration method. Call it on the built service provider, after `Build()`. Decorators wrap the handler in the order you register them. The last one you register is the outermost, so it runs first.

```csharp
using Cat.ServiceRequests.Decorators.ActivitySource.Extensions;
using Cat.ServiceRequests.Decorators.Logging.Extensions;
using Cat.ServiceRequests.Decorators.Validation.Extensions;

var app = builder.Build();

app.Services.AddCatServiceRequestsModuleValidationDecorator();
app.Services.AddCatServiceRequestsModuleLoggingDecorator();
app.Services.AddCatServiceRequestsModuleActivitySourceDecorator();
```

Each decorator has an order number, so the sequence of these calls does not matter. A request runs the activity (`CatDecoratorOrder.Tracing`), then logging (`CatDecoratorOrder.Logging`), then validation (`CatDecoratorOrder.Validation`), then your handler. Pass `order` to a call to use another number. See [Decorator order](../Cat.Decorators/README.md#decorator-order) for the table. Register only the ones you need.

#### Validation

Runs the validators of the request before the handler. An invalid request never reaches the handler. The caller gets the validation failure instead.

Pass `validationRequired: true` to treat a request without a validator as a failure too. The default is `false`, so a request without a validator goes straight to the handler.

```csharp
// Requests without a validator are allowed
app.Services.AddCatServiceRequestsModuleValidationDecorator();

// Requests without a validator fail
app.Services.AddCatServiceRequestsModuleValidationDecorator(validationRequired: true);
```

A validator does nothing on its own. Only this decorator runs it before a handler. When you write a validator for a request and forget the decorator, the request reaches the handler unchecked. The processor logs a warning the first time it handles such a request type, once per type for the life of the application:

```
TodoSaveRequest has a validator, but no validation decorator runs it. Add AddCatServiceRequestsModuleValidationDecorator, or validate the request by hand.
```

What to know:
- **A warning, not an error.** Validating by hand is a fair choice, so the request still runs. Call `AddCatServiceRequestsModuleValidationDecorator` to fix it, or ignore the warning when you validate in the handler.
- **It needs a logger.** Without an `ILogger` in the service provider, the check does nothing.
- **Found by name.** `Cat.ServiceRequests` does not reference `Cat.Validators`, so the check looks for `ICatValidator<>` and the validation decorator by type name. A decorator of your own that wraps the handler keeps working, as long as it stores the handler it wraps in a field of the handler interface type.

Write the validator with [Cat.Validators](../Cat.Validators/README.md).

#### Logging

Logs the start and end of every handler at debug level. A failed response logs its errors.

#### ActivitySource

Starts an activity on the `Cat.ServiceRequests` source around every handler, tagged with `cat.service_requests.type`, the request type. The same name is the meter. It counts the calls in `cat.service_requests.calls` and times them in `cat.service_requests.duration`, with the tags `type` and `outcome` (`success`, `failed` or `exception`). Add that source and meter to your OpenTelemetry setup to collect them:

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource("Cat.ServiceRequests"))
    .WithMetrics(metrics => metrics.AddMeter("Cat.ServiceRequests"));
```

[Cat.Telemetry](../Cat.Telemetry/README.md) adds the source and the meter for you, with those of the other CAT modules.

### Errors and exceptions

The processor never turns a failure into an exception for you. What you get back depends on where the problem sits.

| Situation | What you get |
|-----------|--------------|
| The handler returns `Ok`, `Created` or `NoContent` | A succeeded response. |
| The handler returns `BadRequest`, `NotFound`, `Unauthorized`, `Forbidden`, `Conflict` or `InternalServerError` | A failed response with the errors the handler passed. It has no payload. |
| The validation decorator finds an invalid request | A `BadRequest` response with one error for each failed rule. The handler never runs. See the rule codes in [Cat.Validators](../Cat.Validators/README.md#rules). |
| The validation decorator is on with `validationRequired: true` and the request has no validator | An `InvalidOperationException` from the service provider, because the validator for the request isn't registered. |
| The validator processor returns a response that is neither succeeded nor failed | An `InternalServerError` with `CAT-GEN-1001` and the message `An unexpected response was returned. ({Service})`. This should not happen with the built-in processor. The `CAT-GEN` codes are listed in [Cat.Responses](../Cat.Responses/README.md#define-and-raise-errors). |
| No handler is registered for the request | An `InvalidOperationException` with the message `No decorated service found for service type ICatServiceRequestHandler<YourRequest>`. Check that `AddCatServiceRequestsModule` got a type from the handler's assembly. |
| The handler throws | The original exception reaches the caller as it is. It isn't wrapped in a `TargetInvocationException`. |

Over HTTP, [Cat.Minimal.Api](../Cat.Minimal.Api/README.md) turns each of these into a status code and a problem details body.
<!-- region end: Usage-->
