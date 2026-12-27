using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="OffsetTime" /> values to and from DuckDB <c>TIMETZ</c> values.
/// </summary>
public class DuckDBTimeTzValueConverter : ValueConverter<OffsetTime, DuckDBTimeTz>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBTimeTzValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeTzValueConverter" /> class.
    /// </summary>
    public DuckDBTimeTzValueConverter()
        : base(
            x => new DuckDBTimeTz
            {
                Time = new DuckDBTimeOnly(
                    (byte)x.TimeOfDay.Hour,
                    (byte)x.TimeOfDay.Minute,
                    (byte)x.TimeOfDay.Second,
                    x.TimeOfDay.NanosecondOfSecond / 1000),
                Offset = x.Offset.Seconds
            },
            x => new OffsetTime(
                LocalTime.FromTicksSinceMidnight(
                    ((long)x.Time.Hour * 3600 + x.Time.Min * 60 + x.Time.Sec) * TimeSpan.TicksPerSecond
                    + (long)x.Time.Microsecond * 10),
                Offset.FromSeconds(x.Offset)))
    {
    }
}
