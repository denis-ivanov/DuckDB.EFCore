using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="LocalDateTime" /> values to and from DuckDB <c>TIMESTAMP_S</c> values.
/// </summary>
public class DuckDBTimestampSValueConverter : ValueConverter<LocalDateTime, DuckDBTimestamp>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBTimestampSValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampSValueConverter" /> class.
    /// </summary>
    public DuckDBTimestampSValueConverter()
        : base(
            x => new DuckDBTimestamp(
                new DuckDBDateOnly(x.Year, (byte)x.Month, (byte)x.Day),
                new DuckDBTimeOnly(
                    (byte)x.Hour,
                    (byte)x.Minute,
                    (byte)x.Second,
                    0)),
            x => new LocalDateTime(
                x.Date.Year,
                x.Date.Month,
                x.Date.Day,
                x.Time.Hour,
                x.Time.Min,
                x.Time.Sec))
    {
    }
}