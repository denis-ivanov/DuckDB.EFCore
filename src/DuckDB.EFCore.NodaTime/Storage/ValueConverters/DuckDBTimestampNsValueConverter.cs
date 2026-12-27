using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="LocalDateTime" /> values to and from the provider representation of DuckDB <c>TIMESTAMP_NS</c>.
/// </summary>
public class DuckDBTimestampNsValueConverter : ValueConverter<LocalDateTime, DuckDBTimestamp>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBTimestampNsValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampNsValueConverter" /> class.
    /// </summary>
    public DuckDBTimestampNsValueConverter()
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
