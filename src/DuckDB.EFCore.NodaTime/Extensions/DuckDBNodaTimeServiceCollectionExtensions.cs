using DuckDB.EFCore.NodaTime.Query.Internal;
using DuckDB.EFCore.NodaTime.Storage.Internal;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace DuckDB.EFCore.NodaTime.Extensions;

/// <summary>
///     Extension methods for registering DuckDB NodaTime services.
/// </summary>
public static class DuckDBNodaTimeServiceCollectionExtensions
{
    /// <summary>
    ///     Adds the services required to use NodaTime types with DuckDB.
    /// </summary>
    /// <param name="serviceCollection">The service collection to add the services to.</param>
    /// <returns>The service collection so that additional calls can be chained.</returns>
    public static IServiceCollection AddEntityFrameworkDuckDBNodaTime(
        this IServiceCollection serviceCollection)
    {
        new EntityFrameworkRelationalServicesBuilder(serviceCollection)
            .TryAdd<IRelationalTypeMappingSourcePlugin, DuckDBNodaTimeTypeMappingSourcePlugin>()
            .TryAdd<IMethodCallTranslatorPlugin, DuckDBMethodCallTranslatorPlugin>()
            .TryAdd<IAggregateMethodCallTranslatorPlugin, DuckDBAggregateMethodCallTranslatorPlugin>()
            .TryAdd<IMemberTranslatorPlugin, DuckDBMemberTranslatorPlugin>()
            .TryAdd<IEvaluatableExpressionFilterPlugin, DuckDBEvaluatableExpressionFilterPlugin>();

        return serviceCollection;
    }
}
