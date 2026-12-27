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

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Maps NodaTime <see cref="Instant" /> values to the nanosecond-precision DuckDB <c>TIMESTAMPTZ_NS</c> type.
/// </summary>
public class DuckDBTimestampTzNsTypeMapping : RelationalTypeMapping
{
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;
    private static readonly LocalDateTimePattern LiteralPattern = LocalDateTimePattern.CreateWithInvariantCulture("uuuu'-'MM'-'dd' 'HH':'mm':'ss;FFFFFFFFF");
    /// <summary>
    ///     Gets the default mapping for DuckDB <c>TIMESTAMPTZ_NS</c> values.
    /// </summary>
    public static DuckDBTimestampTzNsTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampTzNsTypeMapping" /> class.
    /// </summary>
    public DuckDBTimestampTzNsTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(Instant),
                    converter: DuckDBTimestampTzNsValueConverter.Instance,
                    jsonValueReaderWriter: JsonInstantNsReaderWriter.Instance),
                "TIMESTAMPTZ_NS",
                dbType: System.Data.DbType.DateTimeOffset))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampTzNsTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBTimestampTzNsTypeMapping(RelationalTypeMappingParameters parameters)
        : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new DuckDBTimestampTzNsTypeMapping(parameters);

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
        return $"TIMESTAMPTZ_NS '{LiteralPattern.Format(utcDateTime)}+00'";
    }

    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
        => DuckDBTimestampTzTypeMapping.GenerateCodeLiteral((Instant)value);
}