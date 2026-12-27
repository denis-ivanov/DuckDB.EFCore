using DuckDB.EFCore.Infrastructure;
using DuckDB.EFCore.NodaTime.Infrastructure.Internal;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace DuckDB.EFCore.NodaTime.Extensions;

/// <summary>
///     DuckDB NodaTime specific extension methods for <see cref="DuckDBDbContextOptionsBuilder" />.
/// </summary>
public static class DuckDBNodaTimeDbContextOptionsBuilderExtensions
{
    /// <summary>
    ///     Configures the context to use NodaTime types with DuckDB.
    /// </summary>
    /// <param name="optionsBuilder">The builder being used to configure the context.</param>
    /// <returns>The options builder so that further configuration can be chained.</returns>
    public static DuckDBDbContextOptionsBuilder UseNodaTime(this DuckDBDbContextOptionsBuilder optionsBuilder)
    {
        var coreOptionsBuilder = ((IRelationalDbContextOptionsBuilderInfrastructure)optionsBuilder).OptionsBuilder;
        
        var extension = coreOptionsBuilder.Options.FindExtension<DuckDBNodaTimeOptionsExtension>()
            ?? new DuckDBNodaTimeOptionsExtension();

        ((IDbContextOptionsBuilderInfrastructure)coreOptionsBuilder).AddOrUpdateExtension(extension);

        return optionsBuilder;
    }
}
