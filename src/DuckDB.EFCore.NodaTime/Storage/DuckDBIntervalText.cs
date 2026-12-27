using DuckDB.NET.Native;
using System.Globalization;

namespace DuckDB.EFCore.NodaTime.Storage;

internal static class DuckDBIntervalText
{
    /// <summary>
    ///     Formats a DuckDB interval as a culture-invariant string containing its months, days, and microseconds.
    /// </summary>
    /// <param name="interval">The interval to format.</param>
    /// <returns>The formatted interval.</returns>
    public static string Format(DuckDBInterval interval)
    {
        var microseconds = unchecked((long)interval.Micros);
        return FormattableString.Invariant(
            $"{interval.Months} months {interval.Days} days {microseconds} microseconds");
    }

    /// <summary>
    ///     Parses the culture-invariant interval string format produced by <see cref="Format" />.
    /// </summary>
    /// <param name="value">The interval string to parse.</param>
    /// <returns>The parsed DuckDB interval.</returns>
    /// <exception cref="FormatException">The string does not contain the expected interval components.</exception>
    public static DuckDBInterval Parse(string value)
    {
        var components = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (components.Length != 6
            || components[1] != "months"
            || components[3] != "days"
            || components[5] != "microseconds")
        {
            throw new FormatException($"Invalid DuckDB interval: {value}");
        }

        var months = int.Parse(components[0], CultureInfo.InvariantCulture);
        var days = int.Parse(components[2], CultureInfo.InvariantCulture);
        var microseconds = long.Parse(components[4], CultureInfo.InvariantCulture);
        return new DuckDBInterval(months, days, unchecked((ulong)microseconds));
    }
}