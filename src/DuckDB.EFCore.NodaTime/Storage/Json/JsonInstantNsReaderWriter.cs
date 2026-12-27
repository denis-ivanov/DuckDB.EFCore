using Microsoft.EntityFrameworkCore.Storage.Json;
using NodaTime;
using NodaTime.Text;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace DuckDB.EFCore.NodaTime.Storage.Json;

/// <summary>
///     Reads and writes NodaTime <see cref="Instant" /> values as ISO-8601 JSON strings for DuckDB <c>TIMESTAMPTZ_NS</c>.
/// </summary>
public class JsonInstantNsReaderWriter : JsonValueReaderWriter<Instant>
{
    private static readonly PropertyInfo InstanceProperty = typeof(JsonInstantNsReaderWriter).GetProperty(nameof(Instance))!;

    /// <summary>
    ///     Gets the singleton JSON reader/writer instance.
    /// </summary>
    public static JsonInstantNsReaderWriter Instance { get; } = new();

    /// <inheritdoc />
    public override Expression ConstructorExpression { get; } = Expression.Property(null, InstanceProperty);

    /// <inheritdoc />
    public override Instant FromJsonTyped(ref Utf8JsonReaderManager manager, object? existingObject = null)
    {
        return InstantPattern.ExtendedIso.Parse(manager.CurrentReader.GetString()!).GetValueOrThrow();
    }

    /// <inheritdoc />
    public override void ToJsonTyped(Utf8JsonWriter writer, Instant value)
    {
        writer.WriteStringValue(InstantPattern.ExtendedIso.Format(value));
    }
}