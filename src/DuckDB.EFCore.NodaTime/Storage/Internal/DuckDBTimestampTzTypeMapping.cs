using DuckDB.EFCore.Extensions.Internal;
using DuckDB.EFCore.NodaTime.Storage.Json;
using DuckDB.EFCore.NodaTime.Storage.ValueConverters;
using DuckDB.NET.Data;
using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using NodaTime.Text;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;
using static DuckDB.EFCore.NodaTime.Utilities.Util;

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Maps NodaTime <see cref="Instant" /> values to the DuckDB <c>TIMESTAMPTZ</c> type.
/// </summary>
public class DuckDBTimestampTzTypeMapping : RelationalTypeMapping
{
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;
    private static readonly MethodInfo FromUtcMethod = typeof(Instant).GetMethod(
        nameof(Instant.FromUtc),
        [typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int)])!;
    private static readonly MethodInfo PlusNanosecondsMethod = typeof(Instant).GetMethod(nameof(Instant.PlusNanoseconds), [typeof(long)])!;
    private static readonly LocalDateTimePattern LiteralPattern = LocalDateTimePattern.CreateWithInvariantCulture("uuuu'-'MM'-'dd' 'HH':'mm':'ss;FFFFFF");

    /// <summary>
    ///     Gets the default mapping for DuckDB <c>TIMESTAMPTZ</c> values.
    /// </summary>
    public static DuckDBTimestampTzTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampTzTypeMapping" /> class.
    /// </summary>
    public DuckDBTimestampTzTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(Instant),
                    converter: DuckDBTimestampTzValueConverter.Instance,
                    jsonValueReaderWriter: JsonInstantReaderWriter.Instance),
                "TIMESTAMPTZ",
                dbType: System.Data.DbType.DateTimeOffset))
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new DuckDBTimestampTzTypeMapping(parameters);

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampTzTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBTimestampTzTypeMapping(RelationalTypeMappingParameters parameters)
        : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override void ConfigureParameter(DbParameter parameter)
    {
        base.ConfigureParameter(parameter);
        ((DuckDBParameter)parameter).RemoveDollarSign();

        if (parameter.Value is DuckDBTimestamp timestamp)
        {
            parameter.Value = new DateTimeOffset(
                    timestamp.Date.Year,
                    timestamp.Date.Month,
                    timestamp.Date.Day,
                    timestamp.Time.Hour,
                    timestamp.Time.Min,
                    timestamp.Time.Sec,
                    0,
                    TimeSpan.Zero)
                .AddTicks((long)timestamp.Time.Microsecond * 10);
        }
    }

    /// <inheritdoc />
    public override MethodInfo GetDataReaderMethod()
        => GetValueMethod;

    /// <inheritdoc />
    protected override string GenerateNonNullSqlLiteral(object value)
    {
        var utcDateTime = ((Instant)Converter!.ConvertFromProvider(value)!).InUtc().LocalDateTime;
        return $"TIMESTAMPTZ '{LiteralPattern.Format(utcDateTime)}+00'";
    }

    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
        => GenerateCodeLiteral((Instant)value);

    internal static Expression GenerateCodeLiteral(Instant instant)
    {
        var utc = instant.InUtc();
        var fromUtc = ConstantCall(FromUtcMethod, utc.Year, utc.Month, utc.Day, utc.Hour, utc.Minute, utc.Second);
        return Expression.Call(
            fromUtc,
            PlusNanosecondsMethod,
            Expression.Constant((long)utc.NanosecondOfSecond));
    }
}
