using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="LocalDateTime" /> values to and from DuckDB <c>TIMESTAMP</c> values.
/// </summary>
public class DuckDBTimestampValueConverter : ValueConverter<LocalDateTime, DuckDBTimestamp>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBTimestampValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampValueConverter" /> class.
    /// </summary>
    public DuckDBTimestampValueConverter()
        : base(
            x => new DuckDBTimestamp(
                new DuckDBDateOnly(x.Year, (byte)x.Month, (byte)x.Day),
                new DuckDBTimeOnly(
                    (byte)x.Hour,
                    (byte)x.Minute,
                    (byte)x.Second,
                    x.NanosecondOfSecond / 1000)),
            x => new LocalDateTime(
                    x.Date.Year,
                    x.Date.Month,
                    x.Date.Day,
                    x.Time.Hour,
                    x.Time.Min,
                    x.Time.Sec)
                .PlusNanoseconds((long)x.Time.Microsecond * 1000))
    {
    }
}