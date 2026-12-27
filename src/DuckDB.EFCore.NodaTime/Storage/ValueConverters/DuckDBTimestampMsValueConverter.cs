using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="LocalDateTime" /> values to and from DuckDB <c>TIMESTAMP_MS</c> values.
/// </summary>
public class DuckDBTimestampMsValueConverter : ValueConverter<LocalDateTime, DuckDBTimestamp>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBTimestampMsValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampMsValueConverter" /> class.
    /// </summary>
    public DuckDBTimestampMsValueConverter()
        : base(
            x => new DuckDBTimestamp(
                new DuckDBDateOnly(x.Year, (byte)x.Month, (byte)x.Day),
                new DuckDBTimeOnly(
                    (byte)x.Hour,
                    (byte)x.Minute,
                    (byte)x.Second,
                    x.NanosecondOfSecond / 1_000_000 * 1000)),
            x => new LocalDateTime(
                    x.Date.Year,
                    x.Date.Month,
                    x.Date.Day,
                    x.Time.Hour,
                    x.Time.Min,
                    x.Time.Sec)
                .PlusNanoseconds((long)(x.Time.Microsecond / 1000 * 1000) * 1000))
    {
    }
}