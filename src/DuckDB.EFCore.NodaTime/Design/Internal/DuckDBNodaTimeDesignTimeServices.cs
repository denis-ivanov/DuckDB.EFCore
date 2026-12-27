using DuckDB.EFCore.NodaTime.Scaffolding.Internal;
using DuckDB.EFCore.NodaTime.Storage.Internal;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace DuckDB.EFCore.NodaTime.Design.Internal;

/// <summary>
///     Registers DuckDB NodaTime services used by Entity Framework Core design-time tools.
/// </summary>
public class DuckDBNodaTimeDesignTimeServices : IDesignTimeServices
{
    /// <inheritdoc />
    public virtual void ConfigureDesignTimeServices(IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddSingleton<IRelationalTypeMappingSourcePlugin, DuckDBNodaTimeTypeMappingSourcePlugin>()
            .AddSingleton<IProviderCodeGeneratorPlugin, DuckDBNodaTimeCodeGeneratorPlugin>();
    }
}
