using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Cat.EventProcessor.Abstractions;
using Cat.Inbox.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Cat.EventProcessor;

/// <summary>
/// Stops the start of the service when a message type needs something that the service did not register, for every transport.
/// It runs in <see cref="StartingAsync"/>, which the host calls on every service before the first <c>StartAsync</c>,
/// so no listener takes a message first, whatever the order of the registrations is.
/// </summary>
internal sealed class ReceiveStartupCheck : IHostedLifecycleService
{
    private readonly ICatReceiveRegistry _registry;
    private readonly IServiceProviderIsService _services;

    public ReceiveStartupCheck(ICatReceiveRegistry registry, IServiceProviderIsService services)
    {
        _registry = registry;
        _services = services;
    }

    public Task StartingAsync(CancellationToken cancellationToken)
    {
        CheckInbox();
        CheckAuthorizer();
        return Task.CompletedTask;
    }

    private void CheckInbox()
    {
        if (_services.IsService(typeof(ICatHandledMessages)) || _services.IsService(typeof(ICatInboxStore)))
        {
            return;
        }

        var names = NamesOf(options => options.UseInbox);
        if (names.Count > 0)
        {
            throw new InvalidOperationException(
                $"The inbox is on for {string.Join(", ", names)}, but no inbox is registered. " +
                "Register one with AddCatInboxEfCore of Cat.Inbox.EFCore, or register an ICatHandledMessages of your own.");
        }
    }

    private void CheckAuthorizer()
    {
        if (_services.IsService(typeof(ICatMessageAuthorizer)))
        {
            return;
        }

        var names = NamesOf(options => options.HasAuthorizationRule);
        if (names.Count > 0)
        {
            throw new InvalidOperationException(
                $"A policy is set for {string.Join(", ", names)}, but no ICatMessageAuthorizer is registered. Register one, such as AddCatEventProcessorAuthorization.");
        }
    }

    private List<string> NamesOf(Func<CatReceiveOptions, bool> needs) =>
        _registry.Registrations.Where(registration => needs(registration.Options))
            .Select(registration => registration.ConfigurationName).ToList();

    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StartedAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StoppingAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StoppedAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
