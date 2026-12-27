using DuckDB.EFCore.NodaTime.Extensions;
using DuckDB.EFCore.NodaTime.Storage.Internal;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace DuckDB.EFCore.NodaTime.Infrastructure.Internal;

/// <summary>
///     Configures the Entity Framework Core services required by the DuckDB NodaTime integration.
/// </summary>
public class DuckDBNodaTimeOptionsExtension : IDbContextOptionsExtension
{
    private DbContextOptionsExtensionInfo? _info;
    
    /// <inheritdoc />
    public virtual void ApplyServices(IServiceCollection services)
        => services.AddEntityFrameworkDuckDBNodaTime();
    
    /// <inheritdoc />
    public virtual DbContextOptionsExtensionInfo Info
        => _info ??= new ExtensionInfo(this);

    /// <inheritdoc />
    public virtual void Validate(IDbContextOptions options)
    {
        var internalServiceProvider = options.FindExtension<CoreOptionsExtension>()?.InternalServiceProvider;

        if (internalServiceProvider is not null)
        {
            using (var scope = internalServiceProvider.CreateScope())
            {
                if (scope.ServiceProvider.GetService<IEnumerable<IRelationalTypeMappingSourcePlugin>>()
                        ?.Any(s => s is DuckDBNodaTimeTypeMappingSourcePlugin)
                    != true)
                {
                    throw new InvalidOperationException(
                        $"{nameof(DuckDBNodaTimeDbContextOptionsBuilderExtensions.UseNodaTime)} requires {nameof(DuckDBNodaTimeServiceCollectionExtensions.AddEntityFrameworkDuckDBNodaTime)} to be called on the internal service provider used.");
                }
            }
        }
    }

    private sealed class ExtensionInfo : DbContextOptionsExtensionInfo
    {
        /// <inheritdoc />
        public ExtensionInfo(IDbContextOptionsExtension extension) : base(extension)
        {
        }

        /// <inheritdoc />
        public override bool IsDatabaseProvider => false;

        /// <inheritdoc />
        public override int GetServiceProviderHashCode()
            => 0;

        /// <inheritdoc />
        public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other)
            => true;

        /// <inheritdoc />
        public override void PopulateDebugInfo(IDictionary<string, string> debugInfo)
            => debugInfo["DuckDB:" + nameof(DuckDBNodaTimeDbContextOptionsBuilderExtensions.UseNodaTime)] = "1";

        /// <inheritdoc />
        public override string LogFragment
            => "using NodaTime ";
    }
}
