using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;
using System.Numerics;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="Period" /> values to and from DuckDB intervals.
/// </summary>
public class DuckDBPeriodValueConverter : ValueConverter<Period, DuckDBInterval>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBPeriodValueConverter Instance { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBPeriodValueConverter" /> class.
    /// </summary>
    public DuckDBPeriodValueConverter()
        : base(period => ToProvider(period), interval => FromProvider(interval))
    {
    }

    private static DuckDBInterval ToProvider(Period period)
    {
        var months = checked(period.Years * 12 + period.Months);
        var days = checked(period.Weeks * 7 + period.Days);
        var nanoseconds =
            (BigInteger)period.Hours * 3_600_000_000_000L
            + (BigInteger)period.Minutes * 60_000_000_000L
            + (BigInteger)period.Seconds * 1_000_000_000L
            + (BigInteger)period.Milliseconds * 1_000_000L
            + (BigInteger)period.Ticks * 100L
            + period.Nanoseconds;
        var microseconds = checked((long)(nanoseconds / 1_000));

        return new DuckDBInterval(months, days, unchecked((ulong)microseconds));
    }

    private static Period FromProvider(DuckDBInterval interval)
    {
        var microseconds = unchecked((long)interval.Micros);
        var seconds = microseconds / 1_000_000;
        var remainingTicks = microseconds % 1_000_000 * 10;

        return Period.FromMonths(interval.Months)
            + Period.FromDays(interval.Days)
            + Period.FromSeconds(seconds)
            + Period.FromTicks(remainingTicks);
    }
}
