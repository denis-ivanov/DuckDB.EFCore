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
///     Translates method calls on NodaTime <see cref="LocalDateTime" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBLocalDateTimeMethodCallTranslator : IMethodCallTranslator
{
    private static readonly MethodInfo Plus = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.Plus), [typeof(Period)])!;
    private static readonly MethodInfo PlusYears = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusYears), [typeof(int)])!;
    private static readonly MethodInfo PlusMonths = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusMonths), [typeof(int)])!;
    private static readonly MethodInfo PlusWeeks = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusWeeks), [typeof(int)])!;
    private static readonly MethodInfo PlusDays = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusDays), [typeof(int)])!;
    private static readonly MethodInfo PlusHours = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusHours), [typeof(int)])!;
    private static readonly MethodInfo PlusMinutes = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusMinutes), [typeof(int)])!;
    private static readonly MethodInfo PlusSeconds = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusSeconds), [typeof(int)])!;
    private static readonly MethodInfo PlusMilliseconds = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.PlusMilliseconds), [typeof(int)])!;

    private static readonly MethodInfo Minus = typeof(LocalDateTime).GetRuntimeMethod(nameof(LocalDateTime.Minus), [typeof(Period)])!;

    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBLocalDateTimeMethodCallTranslator" /> class.
    /// </summary>
    public DuckDBLocalDateTimeMethodCallTranslator(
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
        if (instance is null)
        {
            return null;
        }

        if (method == Plus)
        {
            return _sqlExpressionFactory.DateAdd(instance, arguments[0]);
        }

        if (method == PlusYears)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToYears(arguments[0]));
        }

        if (method == PlusMonths)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToMonths(arguments[0]));
        }

        if (method == PlusWeeks)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToWeeks(arguments[0]));
        }
        
        if (method == PlusDays)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToDays(arguments[0]));
        }

        if (method == PlusHours)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToHours(arguments[0]));
        }

        if (method == PlusMinutes)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToMinutes(arguments[0]));
        }

        if (method == PlusSeconds)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToSeconds(arguments[0]));
        }

        if (method == PlusMilliseconds)
        {
            return _sqlExpressionFactory.DateAdd(instance, _sqlExpressionFactory.ToMilliseconds(arguments[0]));
        }

        if (method == Minus)
        {
            return _sqlExpressionFactory.Subtract(instance, arguments[0], instance.TypeMapping);
        }

        return null;
    }
}
