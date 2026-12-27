using Microsoft.EntityFrameworkCore.Storage.Json;
using NodaTime;
using NodaTime.Text;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace DuckDB.EFCore.NodaTime.Storage.Json;

/// <summary>
///     Reads and writes NodaTime <see cref="OffsetTime" /> values, including their offsets, as JSON strings.
/// </summary>
public class JsonOffsetTimeReaderWriter : JsonValueReaderWriter<OffsetTime>
{
    private static readonly PropertyInfo InstanceProperty = typeof(JsonOffsetTimeReaderWriter).GetProperty(nameof(Instance))!;
    private static readonly OffsetTimePattern Pattern = OffsetTimePattern.CreateWithInvariantCulture("HH':'mm':'ss;FFFFFFo<G>");
    
    /// <summary>
    ///     Gets the singleton JSON reader/writer instance.
    /// </summary>
    public static JsonOffsetTimeReaderWriter Instance { get; } = new();
    
    /// <inheritdoc />
    public override Expression ConstructorExpression { get; } = Expression.Property(null, InstanceProperty);

    /// <inheritdoc />
    public override OffsetTime FromJsonTyped(ref Utf8JsonReaderManager manager, object? existingObject = null)
    {
        return Pattern.Parse(manager.CurrentReader.GetString()!).GetValueOrThrow();
    }

    /// <inheritdoc />
    public override void ToJsonTyped(Utf8JsonWriter writer, OffsetTime value)
    {
        writer.WriteStringValue(Pattern.Format(value));
    }
}
