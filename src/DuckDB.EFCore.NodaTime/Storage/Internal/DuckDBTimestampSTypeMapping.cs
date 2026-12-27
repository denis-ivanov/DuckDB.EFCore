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

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Maps NodaTime <see cref="LocalDateTime" /> values to the second-precision DuckDB <c>TIMESTAMP_S</c> type.
/// </summary>
public class DuckDBTimestampSTypeMapping : RelationalTypeMapping
{
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;
    private static readonly LocalDateTimePattern LiteralPattern = LocalDateTimePattern.CreateWithInvariantCulture("uuuu'-'MM'-'dd' 'HH':'mm':'ss");

    /// <summary>
    ///     Gets the default mapping for DuckDB <c>TIMESTAMP_S</c> values.
    /// </summary>
    public static DuckDBTimestampSTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampSTypeMapping" /> class.
    /// </summary>
    public DuckDBTimestampSTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(LocalDateTime),
                    converter: DuckDBTimestampSValueConverter.Instance,
                    jsonValueReaderWriter: JsonTimestampSReaderWriter.Instance),
                "TIMESTAMP_S",
                dbType: System.Data.DbType.DateTime))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBTimestampSTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBTimestampSTypeMapping(RelationalTypeMappingParameters parameters)
        : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
        => new DuckDBTimestampSTypeMapping(parameters);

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
        var localDateTime = (LocalDateTime)Converter!.ConvertFromProvider(value)!;
        return $"TIMESTAMP_S '{LiteralPattern.Format(localDateTime)}'";
    }

    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
        => DuckDBTimestampNsTypeMapping.GenerateCodeLiteral((LocalDateTime)value);
}
