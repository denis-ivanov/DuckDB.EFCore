using Microsoft.EntityFrameworkCore.Query;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

/// <summary>
///     Provides aggregate method call translators for NodaTime expressions.
/// </summary>
public class DuckDBAggregateMethodCallTranslatorPlugin : IAggregateMethodCallTranslatorPlugin
{
    /// <inheritdoc />
    public IEnumerable<IAggregateMethodCallTranslator> Translators { get; } = Array.Empty<IAggregateMethodCallTranslator>();
}
