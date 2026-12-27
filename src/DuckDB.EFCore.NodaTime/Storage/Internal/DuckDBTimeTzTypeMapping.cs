using DuckDB.EFCore.Extensions.Internal;
using DuckDB.EFCore.NodaTime.Storage.Json;
using DuckDB.EFCore.NodaTime.Storage.ValueConverters;
using DuckDB.NET.Data;
using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Maps NodaTime <see cref="OffsetTime" /> values to the DuckDB <c>TIMETZ</c> type.
/// </summary>
public class DuckDBTimeTzTypeMapping : RelationalTypeMapping
{
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;
    private static readonly ConstructorInfo OffsetTimeConstructor = typeof(OffsetTime).GetConstructor([typeof(LocalTime), typeof(Offset)])!;
    private static readonly MethodInfo OffsetFromSecondsMethod = typeof(Offset).GetMethod(nameof(Offset.FromSeconds), [typeof(int)])!;

    /// <summary>
    ///     Gets the default mapping for DuckDB <c>TIMETZ</c> values.
    /// </summary>
    public static DuckDBTimeTzTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeTzTypeMapping" /> class.
    /// </summary>
    public DuckDBTimeTzTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(OffsetTime),
                    converter: DuckDBTimeTzValueConverter.Instance,
                    jsonValueReaderWriter: JsonOffsetTimeReaderWriter.Instance),
                "TIMETZ",
                dbType: System.Data.DbType.String))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeTzTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBTimeTzTypeMapping(RelationalTypeMappingParameters parameters) : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
    {
        return new DuckDBTimeTzTypeMapping(parameters);
    }

    /// <inheritdoc />
    protected override void ConfigureParameter(DbParameter parameter)
    {
        base.ConfigureParameter(parameter);
        ((DuckDBParameter)parameter).RemoveDollarSign();

        if (parameter.Value is DuckDBTimeTz value)
        {
            parameter.Value = ToTimeTzString(value);
        }
    }

    private static string ToTimeTzString(DuckDBTimeTz value)
    {
        var offsetSeconds = value.Offset;
        var sign = offsetSeconds < 0 ? "-" : "+";
        var absoluteOffsetSeconds = Math.Abs(offsetSeconds);
        var offset = $"{sign}{absoluteOffsetSeconds / 3600:00}:{absoluteOffsetSeconds % 3600 / 60:00}";

        if (absoluteOffsetSeconds % 60 != 0)
        {
            offset += $":{absoluteOffsetSeconds % 60:00}";
        }

        return $"{value.Time.Hour:00}:{value.Time.Min:00}:{value.Time.Sec:00}.{value.Time.Microsecond:000000}{offset}";
    }

    /// <inheritdoc />
    public override MethodInfo GetDataReaderMethod()
        => GetValueMethod;

    /// <inheritdoc />
    protected override string GenerateNonNullSqlLiteral(object value)
        => $"TIMETZ '{ToTimeTzString((DuckDBTimeTz)value)}'";

    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
    {
        var offsetTime = (OffsetTime)value;
        return Expression.New(
            OffsetTimeConstructor,
            DuckDBTimeNsTypeMapping.GenerateCodeLiteral(offsetTime.TimeOfDay),
            Expression.Call(OffsetFromSecondsMethod, Expression.Constant(offsetTime.Offset.Seconds)));
    }
}
