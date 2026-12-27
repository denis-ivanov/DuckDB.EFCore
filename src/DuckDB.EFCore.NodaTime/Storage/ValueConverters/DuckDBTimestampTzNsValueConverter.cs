using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="Instant" /> values to and from the provider representation of DuckDB <c>TIMESTAMPTZ_NS</c>.
/// </summary>
public class DuckDBTimestampTzNsValueConverter : ValueConverter<Instant, DuckDBTimestamp>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBTimestampTzNsValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampTzNsValueConverter" /> class.
    /// </summary>
    public DuckDBTimestampTzNsValueConverter()
        : base(
            x => new DuckDBTimestamp(
                new DuckDBDateOnly(x.InUtc().Year, (byte)x.InUtc().Month, (byte)x.InUtc().Day),
                new DuckDBTimeOnly(
                    (byte)x.InUtc().Hour,
                    (byte)x.InUtc().Minute,
                    (byte)x.InUtc().Second,
                    x.InUtc().NanosecondOfSecond / 1000)),
            x => Instant.FromUtc(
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