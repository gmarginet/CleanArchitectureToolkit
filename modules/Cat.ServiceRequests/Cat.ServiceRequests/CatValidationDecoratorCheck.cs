using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cat.ServiceRequests;

/// <summary>
/// Warns once per request type when a validator is registered for it and no validation decorator runs before the handler.
/// <c>Cat.ServiceRequests</c> does not reference <c>Cat.Validators</c> or the validation decorator, so the check finds both by type name.
/// A unit test pins the two names.
/// </summary>
internal sealed class CatValidationDecoratorCheck
{
    /// <summary>The full name of <c>ICatValidator&lt;TModel&gt;</c> of <c>Cat.Validators.Abstractions</c>.</summary>
    internal const string ValidatorTypeName = "Cat.Validators.Abstractions.ICatValidator`1";

    /// <summary>The full name of the class that holds the validation decorators.</summary>
    internal const string DecoratorTypeName = "Cat.ServiceRequests.Decorators.Validation.ValidationDecorator";

    private const BindingFlags FieldFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private readonly ConcurrentDictionary<Type, bool> _checked = new ConcurrentDictionary<Type, bool>();
    private readonly ILogger<CatValidationDecoratorCheck>? _logger;

    /// <summary>
    /// Creates the check.
    /// </summary>
    /// <param name="logger">Gets the warning. Without a logger the check does nothing.</param>
    public CatValidationDecoratorCheck(ILogger<CatValidationDecoratorCheck>? logger = null)
    {
        _logger = logger;
    }

    /// <summary>
    /// Checks a request type the first time it is handled.
    /// </summary>
    /// <param name="provider">The scope that resolved the handler. It holds the validators.</param>
    /// <param name="requestType">The type of the request.</param>
    /// <param name="handlerType">The handler interface that was resolved, such as <c>ICatServiceRequestHandler&lt;TRequest&gt;</c>.</param>
    /// <param name="decoratedHandler">The handler with its decorators.</param>
    public void CheckOnce(IServiceProvider provider, Type requestType, Type handlerType, object decoratedHandler)
    {
        if (_logger is null || !_checked.TryAdd(requestType, true))
        {
            return;
        }

        if (!HasValidator(provider, requestType) || HasValidationDecorator(decoratedHandler, handlerType))
        {
            return;
        }

        _logger.LogWarning(
            "{RequestType} has a validator, but no validation decorator runs it. Add AddCatServiceRequestsModuleValidationDecorator, or validate the request by hand.",
            requestType.Name);
    }

    private static bool HasValidator(IServiceProvider provider, Type requestType)
    {
        var openValidator = FindValidatorType();
        if (openValidator is null)
        {
            return false;
        }

        var validators = provider.GetService(typeof(System.Collections.Generic.IEnumerable<>).MakeGenericType(openValidator.MakeGenericType(requestType)));
        return validators is IEnumerable list && list.GetEnumerator().MoveNext();
    }

    private static Type? FindValidatorType()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(ValidatorTypeName, throwOnError: false);
            if (type is not null)
            {
                return type;
            }
        }

        return null;
    }

    // A decorator keeps the handler it wraps in a field of the handler interface type. Follow it inward and look for the validation decorator.
    private static bool HasValidationDecorator(object handler, Type handlerType)
    {
        object? current = handler;
        for (var depth = 0; current is not null && depth < 32; depth++)
        {
            if (current.GetType().DeclaringType?.FullName == DecoratorTypeName)
            {
                return true;
            }

            current = FindInner(current, handlerType);
        }

        return false;
    }

    private static object? FindInner(object decorator, Type handlerType)
    {
        for (var type = decorator.GetType(); type is not null && type != typeof(object); type = type.BaseType)
        {
            foreach (var field in type.GetFields(FieldFlags))
            {
                if (field.FieldType == handlerType)
                {
                    return field.GetValue(decorator);
                }
            }
        }

        return null;
    }
}
