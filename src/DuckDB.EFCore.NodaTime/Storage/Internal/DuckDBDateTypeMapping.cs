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
///     Maps NodaTime <see cref="LocalDate" /> values to the DuckDB <c>DATE</c> type.
/// </summary>
public class DuckDBDateTypeMapping : RelationalTypeMapping
{
    private static readonly ConstructorInfo Constructor = typeof(LocalDate).GetConstructor([typeof(int), typeof(int), typeof(int)])!;
    private static readonly MethodInfo GetValueMethod = typeof(DuckDBDataReader).GetRuntimeMethod(nameof(DuckDBDataReader.GetProviderSpecificValue), [typeof(int)])!;

    /// <summary>
    ///     Gets the default mapping for DuckDB <c>DATE</c> values.
    /// </summary>
    public static DuckDBDateTypeMapping Default { get; } = new();

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBDateTypeMapping" /> class.
    /// </summary>
    public DuckDBDateTypeMapping()
        : base(
            new RelationalTypeMappingParameters(
                new CoreTypeMappingParameters(
                    typeof(LocalDate),
                    converter: DuckDBDateValueConverter.Instance,
                    jsonValueReaderWriter: JsonLocalDateReaderWriter.Instance),
            "DATE",
                dbType: System.Data.DbType.Date))
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBDateTypeMapping" /> class with the specified parameters.
    /// </summary>
    /// <param name="parameters">The parameters used to configure the mapping.</param>
    protected DuckDBDateTypeMapping(RelationalTypeMappingParameters parameters)
        : base(parameters)
    {
    }

    /// <inheritdoc />
    protected override RelationalTypeMapping Clone(RelationalTypeMappingParameters parameters)
    {
        return new DuckDBDateTypeMapping(parameters);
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
        var localDate = (LocalDate)Converter!.ConvertFromProvider(value)!;
        return $"DATE '{LocalDatePattern.Iso.Format(localDate)}'";
    }
    
    /// <inheritdoc />
    public override Expression GenerateCodeLiteral(object value)
    {
        var date = (LocalDate)value;
        return ConstantNew(Constructor, date.Year, date.Month, date.Day);
    }
}
