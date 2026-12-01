using Cat.EventProcessor.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cat.EventProcessor.Authorization;

/// <summary>
/// Checks the authorization of messages when the service starts, so a mistake shows at startup and not on the first message.
/// The JWT bearer options of the scheme must be able to validate a token, and every policy name must exist.
/// The message types without a rule are logged.
/// </summary>
internal sealed class AuthorizationStartupCheck : IHostedService
{
    private readonly ICatReceiveRegistry _registry;
    private readonly IAuthorizationPolicyProvider _policies;
    private readonly IOptionsMonitor<JwtBearerOptions> _jwtOptions;
    private readonly IOptions<CatMessageAuthorizationOptions> _options;
    private readonly ILogger<AuthorizationStartupCheck> _logger;

    public AuthorizationStartupCheck(ICatReceiveRegistry registry, IAuthorizationPolicyProvider policies, IOptionsMonitor<JwtBearerOptions> jwtOptions,
        IOptions<CatMessageAuthorizationOptions> options, ILogger<AuthorizationStartupCheck> logger)
    {
        _registry = registry;
        _policies = policies;
        _jwtOptions = jwtOptions;
        _options = options;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        CheckTokenValidation();

        var withoutRule = new List<string>();
        var open = new List<string>();
        var openWithRule = new List<string>();

        foreach (var registration in _registry.Registrations)
        {
            if (!registration.Options.HasAuthorizationRule)
            {
                (registration.Options.AllowAnonymous ? open : withoutRule).Add(registration.MessageType.Name);
                continue;
            }

            if (registration.Options.AllowAnonymous)
            {
                openWithRule.Add(registration.MessageType.Name);
            }

            var policy = registration.Options.Policy;
            if (!string.IsNullOrWhiteSpace(policy) && await _policies.GetPolicyAsync(policy!).ConfigureAwait(false) == null)
            {
                throw new InvalidOperationException(
                    $"The policy {policy} of {registration.MessageType.Name} does not exist. Define it with AddAuthorization, or fix the name.");
            }
        }

        if (open.Count > 0)
        {
            _logger.LogInformation("These message types are open on purpose (AllowAnonymous): {MessageTypes}", string.Join(", ", open));
        }

        if (openWithRule.Count > 0)
        {
            _logger.LogWarning(
                "These message types set AllowAnonymous and also have a policy or a rule. The policy or rule still applies, so they are not open: {MessageTypes}",
                string.Join(", ", openWithRule));
        }

        if (withoutRule.Count > 0)
        {
            _logger.LogWarning("These message types have no authorization policy and no rule: {MessageTypes}", string.Join(", ", withoutRule));
        }
    }

    /// <summary>
    /// Stops the start when the JWT bearer options that the validator reads cannot validate any token. It reads the options and not
    /// the registered schemes, because a worker without <c>AddAuthentication</c> has no scheme provider, and a worker that only configures
    /// the options works. A wrong value, such as a mistyped authority, still passes.
    /// </summary>
    private void CheckTokenValidation()
    {
        var scheme = _options.Value.AuthenticationScheme;
        var jwt = _jwtOptions.Get(scheme);
        var parameters = jwt.TokenValidationParameters;

        var configured = !string.IsNullOrWhiteSpace(jwt.Authority)
            || !string.IsNullOrWhiteSpace(jwt.MetadataAddress)
            || jwt.ConfigurationManager != null
            || jwt.Configuration != null
            || parameters.IssuerSigningKey != null
            || parameters.IssuerSigningKeys?.Any() == true
            || parameters.IssuerSigningKeyResolver != null
            || parameters.IssuerSigningKeyResolverUsingConfiguration != null
            || parameters.SignatureValidator != null
            || parameters.SignatureValidatorUsingConfiguration != null;

        if (!configured)
        {
            throw new InvalidOperationException(
                $"The JWT bearer options of the scheme {scheme} have no Authority, no MetadataAddress, no Configuration and no signing key, " +
                "so every message with a token would be dead lettered as Unauthorized. " +
                $"Register the scheme with AddAuthentication().AddJwtBearer(\"{scheme}\", ...), or set AuthenticationScheme to the scheme of the service.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
