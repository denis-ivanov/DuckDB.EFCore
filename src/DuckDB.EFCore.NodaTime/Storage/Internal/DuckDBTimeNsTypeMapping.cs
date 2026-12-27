using DuckDB.EFCore.Extensions.Internal;
using DuckDB.EFCore.NodaTime.Storage.Json;
using DuckDB.EFCore.NodaTime.Storage.ValueConverters;
using DuckDB.NET.Data;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using NodaTime.Text;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;
using static DuckDB.EFCore.NodaTime.Utilities.Util;

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Maps NodaTime <see cref="LocalTime" /> values to the nanosecond-precision DuckDB <c>TIME_NS</c> type.
/// </summary>
public class DuckDBTimeNsTypeMapping : RelationalTypeMapping
{
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;
    private static readonly LocalTimePattern LiteralPattern = LocalTimePattern.CreateWithInvariantCulture("HH':'mm':'ss;FFFFFFFFF");
    
    private static readonly ConstructorInfo ConstructorWithMinutes =
        typeof(LocalTime).GetConstructor([typeof(int), typeof(int)])!;

    private static readonly ConstructorInfo ConstructorWithSeconds =
        typeof(LocalTime).GetConstructor([typeof(int), typeof(int), typeof(int)])!;

    private static readonly MethodInfo FromHourMinuteSecondNanosecondMethod =
        typeof(LocalTime).GetMethod(
            nameof(LocalTime.FromHourMinuteSecondNanosecond),
            [typeof(int), typeof(int), typeof(int), typeof(long)])!;

    /// <summary>
    ///     Gets the default mapping for DuckDB <c>TIME_NS</c> values.
    /// </summary>
    public static DuckDBTimeNsTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeNsTypeMapping" /> class.
    /// </summary>
    public DuckDBTimeNsTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(LocalTime),
                    converter: DuckDBTimeNsValueConverter.Instance,
                    jsonValueReaderWriter: JsonLocalTimeNsReaderWriter.Instance),
                "TIME_NS",
                dbType: System.Data.DbType.Time))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeNsTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBTimeNsTypeMapping(RelationalTypeMappingParameters parameters)
        : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
    {
        return new DuckDBTimeNsTypeMapping(parameters);
    }

    /// <inheritdoc />
    protected override void ConfigureParameter(DbParameter parameter)
    {
        base.ConfigureParameter(parameter);
        ((DuckDBParameter)parameter).RemoveDollarSign();
    }

    /// <inheritdoc />
    public override MethodInfo GetDataReaderMethod()
        => GetValueMethod;

    /// <inheritdoc />
    protected override string GenerateNonNullSqlLiteral(object value)
    {
        var localTime = (LocalTime)Converter!.ConvertFromProvider(value)!;
        return $"TIME_NS '{LiteralPattern.Format(localTime)}'";
    }
    
    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
        => GenerateCodeLiteral((LocalTime)value);

    internal static Expression GenerateCodeLiteral(LocalTime time)
    {
        return time.NanosecondOfSecond != 0
            ? ConstantCall(FromHourMinuteSecondNanosecondMethod, time.Hour, time.Minute, time.Second, (long)time.NanosecondOfSecond)
            : time.Second != 0
                ? ConstantNew(ConstructorWithSeconds, time.Hour, time.Minute, time.Second)
                : ConstantNew(ConstructorWithMinutes, time.Hour, time.Minute);
    }
}
