using DuckDB.EFCore.NodaTime.Storage.Json;
using DuckDB.EFCore.NodaTime.Storage.ValueConverters;
using DuckDB.EFCore.Extensions.Internal;
using DuckDB.NET.Data;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using NodaTime.Text;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Maps NodaTime <see cref="LocalTime" /> values to the DuckDB <c>TIME</c> type.
/// </summary>
public class DuckDBTimeTypeMapping : RelationalTypeMapping
{
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;
    private static readonly LocalTimePattern LiteralPattern = LocalTimePattern.CreateWithInvariantCulture("HH':'mm':'ss;FFFFFF");
    
    /// <summary>
    ///     Gets the default mapping for DuckDB <c>TIME</c> values.
    /// </summary>
    public static DuckDBTimeTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeTypeMapping" /> class.
    /// </summary>
    public DuckDBTimeTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(LocalTime),
                    converter: DuckDBTimeValueConverter.Instance,
                    jsonValueReaderWriter: JsonLocalTimeReaderWriter.Instance),
                "TIME",
                dbType: System.Data.DbType.Time))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimeTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBTimeTypeMapping(RelationalTypeMappingParameters parameters) : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
    {
        return new DuckDBTimeTypeMapping(parameters);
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
        return $"TIME '{LiteralPattern.Format(localTime)}'";
    }

    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
        => DuckDBTimeNsTypeMapping.GenerateCodeLiteral((LocalTime)value);
}
