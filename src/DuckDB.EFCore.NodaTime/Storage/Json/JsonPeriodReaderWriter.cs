using DuckDB.EFCore.NodaTime.Storage;
using DuckDB.EFCore.NodaTime.Storage.ValueConverters;
using Microsoft.EntityFrameworkCore.Storage.Json;
using DuckDB.NET.Native;
using NodaTime;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace DuckDB.EFCore.NodaTime.Storage.Json;

/// <summary>
///     Reads and writes NodaTime <see cref="Period" /> values using DuckDB's interval text representation in JSON.
/// </summary>
public class JsonPeriodReaderWriter : JsonValueReaderWriter<Period>
{
    private static readonly PropertyInfo InstanceProperty = typeof(JsonPeriodReaderWriter).GetProperty(nameof(Instance))!;

    /// <summary>
    ///     Gets the singleton JSON reader/writer instance.
    /// </summary>
    public static JsonPeriodReaderWriter Instance { get; } = new();

    /// <inheritdoc />
    public override Expression ConstructorExpression => Expression.Property(null, InstanceProperty);

    /// <inheritdoc />
    public override Period FromJsonTyped(ref Utf8JsonReaderManager manager, object? existingObject = null)
    {
        var interval = DuckDBIntervalText.Parse(manager.CurrentReader.GetString()!);
        return (Period)DuckDBPeriodValueConverter.Instance.ConvertFromProvider(interval)!;
    }

    /// <inheritdoc />
    public override void ToJsonTyped(Utf8JsonWriter writer, Period value)
    {
        var interval = (DuckDBInterval)DuckDBPeriodValueConverter.Instance.ConvertToProvider(value)!;
        writer.WriteStringValue(DuckDBIntervalText.Format(interval));
    }
}