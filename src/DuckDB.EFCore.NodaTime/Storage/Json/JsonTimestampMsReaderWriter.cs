using Microsoft.EntityFrameworkCore.Storage.Json;
using NodaTime;
using NodaTime.Text;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace DuckDB.EFCore.NodaTime.Storage.Json;

/// <summary>
///     Reads and writes NodaTime <see cref="LocalDateTime" /> values as ISO-8601 JSON strings for DuckDB <c>TIMESTAMP_MS</c>.
/// </summary>
public class JsonTimestampMsReaderWriter : JsonValueReaderWriter<LocalDateTime>
{
    private static readonly PropertyInfo InstanceProperty = typeof(JsonTimestampMsReaderWriter).GetProperty(nameof(Instance))!;

    /// <summary>
    ///     Gets the singleton JSON reader/writer instance.
    /// </summary>
    public static JsonTimestampMsReaderWriter Instance { get; } = new();

    /// <inheritdoc />
    public override Expression ConstructorExpression { get; } = Expression.Property(null, InstanceProperty);

    /// <inheritdoc />
    public override LocalDateTime FromJsonTyped(ref Utf8JsonReaderManager manager, object? existingObject = null)
        => LocalDateTimePattern.ExtendedIso.Parse(manager.CurrentReader.GetString()!).GetValueOrThrow();

    /// <inheritdoc />
    public override void ToJsonTyped(Utf8JsonWriter writer, LocalDateTime value)
        => writer.WriteStringValue(LocalDateTimePattern.ExtendedIso.Format(value));
}