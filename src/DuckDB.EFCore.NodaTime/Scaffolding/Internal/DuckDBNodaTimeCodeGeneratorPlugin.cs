using DuckDB.EFCore.Infrastructure;
using DuckDB.EFCore.NodaTime.Extensions;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Scaffolding;
using System.Reflection;

namespace DuckDB.EFCore.NodaTime.Scaffolding.Internal;

/// <summary>
///     Generates DuckDB NodaTime configuration code for reverse-engineered contexts.
/// </summary>
public class DuckDBNodaTimeCodeGeneratorPlugin : ProviderCodeGeneratorPlugin
{
    private static readonly MethodInfo UseNodaTimeMethodInfo
        = typeof(DuckDBNodaTimeDbContextOptionsBuilderExtensions).GetRuntimeMethod(
            nameof(DuckDBNodaTimeDbContextOptionsBuilderExtensions.UseNodaTime),
            [typeof(DuckDBDbContextOptionsBuilder)])!;
    
    /// <inheritdoc />
    public override MethodCallCodeFragment GenerateProviderOptions()
        => new(UseNodaTimeMethodInfo);
}
