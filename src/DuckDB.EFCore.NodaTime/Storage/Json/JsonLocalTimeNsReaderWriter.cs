using Microsoft.EntityFrameworkCore.Storage.Json;
using NodaTime;
using NodaTime.Text;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace DuckDB.EFCore.NodaTime.Storage.Json;

/// <summary>
///     Reads and writes NodaTime <see cref="LocalTime" /> values as ISO-8601 JSON strings for DuckDB <c>TIME_NS</c>.
/// </summary>
public class JsonLocalTimeNsReaderWriter : JsonValueReaderWriter<LocalTime>
{
    private static readonly PropertyInfo InstanceProperty = typeof(JsonLocalTimeNsReaderWriter).GetProperty(nameof(Instance))!;

    /// <summary>
    ///     Gets the singleton JSON reader/writer instance.
    /// </summary>
    public static JsonLocalTimeNsReaderWriter Instance { get; } = new();

    /// <inheritdoc />
    public override Expression ConstructorExpression { get; } = Expression.Property(null, InstanceProperty);

    /// <inheritdoc />
    public override LocalTime FromJsonTyped(ref Utf8JsonReaderManager manager, object? existingObject = null)
        => LocalTimePattern.LongExtendedIso.Parse(manager.CurrentReader.GetString()!).GetValueOrThrow();

    /// <inheritdoc />
    public override void ToJsonTyped(Utf8JsonWriter writer, LocalTime value)
        => writer.WriteStringValue(LocalTimePattern.LongExtendedIso.Format(value));
}
