using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.ValueConverters;

/// <summary>
///     Converts NodaTime <see cref="LocalDate" /> values to and from DuckDB date values.
/// </summary>
public class DuckDBDateValueConverter : ValueConverter<LocalDate, DuckDBDateOnly>
{
    /// <summary>
    ///     Gets the singleton converter instance.
    /// </summary>
    public static DuckDBDateValueConverter Instance { get; } = new();
    
    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBDateValueConverter" /> class.
    /// </summary>
    public DuckDBDateValueConverter()
        : base(
            x => new DuckDBDateOnly(x.Year, (byte)x.Month, (byte)x.Day), 
            x => new LocalDate(x.Year, x.Month, x.Day))
    {
    }
}
