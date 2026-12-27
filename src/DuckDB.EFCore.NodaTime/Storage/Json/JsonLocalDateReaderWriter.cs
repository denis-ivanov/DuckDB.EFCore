using Microsoft.EntityFrameworkCore.Storage.Json;
using NodaTime;
using NodaTime.Text;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace DuckDB.EFCore.NodaTime.Storage.Json;

/// <summary>
///     Reads and writes NodaTime <see cref="LocalDate" /> values as ISO calendar-date JSON strings.
/// </summary>
public class JsonLocalDateReaderWriter : JsonValueReaderWriter<LocalDate>
{
    private static readonly PropertyInfo InstanceProperty = typeof(JsonLocalDateReaderWriter).GetProperty(nameof(Instance))!;
    
    /// <summary>
    ///     Gets the singleton JSON reader/writer instance.
    /// </summary>
    public static JsonLocalDateReaderWriter Instance { get; } = new();

    /// <inheritdoc />
    public override Expression ConstructorExpression => Expression.Property(null, InstanceProperty);
    
    /// <inheritdoc />
    public override LocalDate FromJsonTyped(ref Utf8JsonReaderManager manager, object? existingObject = null)
    {
        var s = manager.CurrentReader.GetString()!;

        return LocalDatePattern.Iso.Parse(s).GetValueOrThrow();
    }

    /// <inheritdoc />
    public override void ToJsonTyped(Utf8JsonWriter writer, LocalDate value)
    {
        writer.WriteStringValue(LocalDatePattern.Iso.Format(value));
    }
}
