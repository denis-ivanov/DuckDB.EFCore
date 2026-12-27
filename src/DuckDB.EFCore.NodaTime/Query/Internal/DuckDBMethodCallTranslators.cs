using DuckDB.EFCore.Query.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using System.Reflection;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

/// <summary>
///     Translates method calls on NodaTime <see cref="LocalDate" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBNodaTimeLocalDateMethodCallTranslator : IMethodCallTranslator
{
    private static readonly MethodInfo Plus = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.Plus), [typeof(Period)])!;
    private static readonly MethodInfo PlusYears = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.PlusYears), [typeof(int)])!;
    private static readonly MethodInfo PlusMonths = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.PlusMonths), [typeof(int)])!;
    private static readonly MethodInfo PlusWeeks = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.PlusWeeks), [typeof(int)])!;
    private static readonly MethodInfo PlusDays = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.PlusDays), [typeof(int)])!;
    private static readonly MethodInfo Minus = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.Minus), [typeof(Period)])!;

    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBNodaTimeLocalDateMethodCallTranslator" /> class.
    /// </summary>
    public DuckDBNodaTimeLocalDateMethodCallTranslator(
        DuckDBSqlExpressionFactory sqlExpressionFactory,
        IRelationalTypeMappingSource typeMappingSource)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
        _typeMappingSource = typeMappingSource;
    }

    /// <inheritdoc />
    public SqlExpression? Translate(
        SqlExpression? instance,
        MethodInfo method,
        IReadOnlyList<SqlExpression> arguments,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (method == Plus && instance is not null)
        {
            return _sqlExpressionFactory.DateAdd(instance, arguments[0]);
        }
        
        if (method == PlusYears && instance is not null)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToYears(arguments[0]));
        }
        
        if (method == PlusMonths && instance is not null)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToMonths(arguments[0]));
        }
        
        if (method == PlusWeeks && instance is not null)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToWeeks(arguments[0]));
        }
        
        if (method == PlusDays && instance is not null)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToDays(arguments[0]));
        }
        
        if (method == Minus && instance is not null)
        {
            return _sqlExpressionFactory.Subtract(instance, arguments[0], instance.TypeMapping);
        }
        
        return null;
    }
}
