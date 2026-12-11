using System;
using System.Linq;
using Cat.Dapper.Abstractions;
using Cat.Dapper.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Cat.Dapper.MySql.Extensions;

/// <summary>
/// Registration helpers for Dapper on MySQL.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the MySQL connection factory as a singleton, with the connection string, and the scoped session of
    /// <see cref="Cat.Dapper.Extensions.ServiceCollectionExtensions.AddCatDapperModule"/>.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="connectionString">The connection string of the database.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a connection factory is already registered. A developer with an own factory calls <c>AddCatDapperModule</c>.</exception>
    public static IServiceCollection AddCatDapperMySql(this IServiceCollection services, string connectionString)
    {
        if (services.Any(descriptor => descriptor.ServiceType == typeof(ICatDbConnectionFactory)))
        {
            throw new InvalidOperationException(
                "A connection factory is already registered, and AddCatDapperMySql does not replace it. " +
                "Call AddCatDapperModule to keep your own factory.");
        }

        services.AddSingleton<ICatDbConnectionFactory>(new MySqlConnectionFactory(connectionString));
        return services.AddCatDapperModule();
    }
}
