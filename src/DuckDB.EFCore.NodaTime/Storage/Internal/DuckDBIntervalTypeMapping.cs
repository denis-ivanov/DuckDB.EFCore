using DuckDB.EFCore.Extensions.Internal;
using DuckDB.EFCore.NodaTime.Storage;
using DuckDB.EFCore.NodaTime.Storage.Json;
using DuckDB.EFCore.NodaTime.Storage.ValueConverters;
using DuckDB.NET.Data;
using DuckDB.NET.Native;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;
using static DuckDB.EFCore.NodaTime.Utilities.Util;

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Maps NodaTime <see cref="Period" /> values to the DuckDB <c>INTERVAL</c> type.
/// </summary>
public class DuckDBIntervalTypeMapping : RelationalTypeMapping
{
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;
    private static readonly MethodInfo FromMonthsMethod = typeof(Period).GetMethod(nameof(Period.FromMonths), [typeof(int)])!;
    private static readonly MethodInfo FromDaysMethod = typeof(Period).GetMethod(nameof(Period.FromDays), [typeof(int)])!;
    private static readonly MethodInfo FromSecondsMethod = typeof(Period).GetMethod(nameof(Period.FromSeconds), [typeof(long)])!;
    private static readonly MethodInfo FromTicksMethod = typeof(Period).GetMethod(nameof(Period.FromTicks), [typeof(long)])!;
    private static readonly MethodInfo AdditionMethod = typeof(Period).GetMethod("op_Addition", [typeof(Period), typeof(Period)])!;

    /// <summary>
    ///     Gets the default mapping for DuckDB <c>INTERVAL</c> values.
    /// </summary>
    public static DuckDBIntervalTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBIntervalTypeMapping" /> class.
    /// </summary>
    public DuckDBIntervalTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(Period),
                    converter: DuckDBPeriodValueConverter.Instance,
                    jsonValueReaderWriter: JsonPeriodReaderWriter.Instance),
                "INTERVAL"))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBIntervalTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBIntervalTypeMapping(RelationalTypeMappingParameters parameters)
        : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new DuckDBIntervalTypeMapping(parameters);

    /// <inheritdoc />
    protected override void ConfigureParameter(DbParameter parameter)
    {
        base.ConfigureParameter(parameter);

        if (parameter.Value is DuckDBInterval interval)
        {
            parameter.Value = DuckDBIntervalText.Format(interval);
        }

        ((DuckDBParameter)parameter).RemoveDollarSign();
    }

    /// <inheritdoc />
    public override MethodInfo GetDataReaderMethod()
        => GetValueMethod;

    /// <inheritdoc />
    protected override string GenerateNonNullSqlLiteral(object value)
    {
        var period = (Period)Converter!.ConvertFromProvider(value)!;
        var interval = (DuckDBInterval)Converter.ConvertToProvider(period)!;
        return $"INTERVAL '{DuckDBIntervalText.Format(interval)}'";
    }

    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
    {
        var interval = (DuckDBInterval)Converter!.ConvertToProvider(value)!;
        var microseconds = unchecked((long)interval.Micros);
        Expression expression = ConstantCall(FromMonthsMethod, interval.Months);
        expression = Expression.Add(expression, ConstantCall(FromDaysMethod, interval.Days), AdditionMethod);
        expression = Expression.Add(expression, ConstantCall(FromSecondsMethod, microseconds / 1_000_000), AdditionMethod);
        return Expression.Add(
            expression,
            ConstantCall(FromTicksMethod, microseconds % 1_000_000 * 10),
            AdditionMethod);
    }
}