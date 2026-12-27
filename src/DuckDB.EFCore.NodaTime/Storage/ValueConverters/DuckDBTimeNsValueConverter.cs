using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="LocalTime" /> values to and from the provider representation of DuckDB <c>TIME_NS</c>.
/// </summary>
public class DuckDBTimeNsValueConverter : ValueConverter<LocalTime, DuckDBTimeOnly>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBTimeNsValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeNsValueConverter" /> class.
    /// </summary>
    public DuckDBTimeNsValueConverter()
        : base(
            x => new DuckDBTimeOnly(
                (byte)x.Hour,
                (byte)x.Minute,
                (byte)x.Second,
                x.NanosecondOfSecond / 1000),
            x => LocalTime.FromTicksSinceMidnight(
                ((long)x.Hour * 3600 + x.Min * 60 + x.Sec) * TimeSpan.TicksPerSecond
                + (long)x.Microsecond * 10))
    {
    }
}
