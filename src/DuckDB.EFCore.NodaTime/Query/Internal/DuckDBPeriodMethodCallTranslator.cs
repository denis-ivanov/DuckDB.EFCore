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
///     Translates factory method calls for NodaTime <see cref="Period" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBPeriodMethodCallTranslator : IMethodCallTranslator
{
    private static readonly MethodInfo FromYears = typeof(Period).GetRuntimeMethod(nameof(Period.FromYears), [typeof(int)])!;
    private static readonly MethodInfo FromMonths = typeof(Period).GetRuntimeMethod(nameof(Period.FromMonths), [typeof(int)])!;
    private static readonly MethodInfo FromWeeks = typeof(Period).GetRuntimeMethod(nameof(Period.FromWeeks), [typeof(int)])!;
    private static readonly MethodInfo FromDays = typeof(Period).GetRuntimeMethod(nameof(Period.FromDays), [typeof(int)])!;
    private static readonly MethodInfo FromHours = typeof(Period).GetRuntimeMethod(nameof(Period.FromHours), [typeof(int)])!;
    private static readonly MethodInfo FromMinutes = typeof(Period).GetRuntimeMethod(nameof(Period.FromMinutes), [typeof(int)])!;
    private static readonly MethodInfo FromSeconds = typeof(Period).GetRuntimeMethod(nameof(Period.FromSeconds), [typeof(int)])!;
    private static readonly MethodInfo FromMilliseconds = typeof(Period).GetRuntimeMethod(nameof(Period.FromMilliseconds), [typeof(int)])!;

    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBPeriodMethodCallTranslator" /> class.
    /// </summary>
    public DuckDBPeriodMethodCallTranslator(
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
        if (method == FromYears)
        {
            return _sqlExpressionFactory.ToYears(arguments[0]);
        }

        if (method == FromMonths)
        {
            return _sqlExpressionFactory.ToMonths(arguments[0]);
        }

        if (method == FromWeeks)
        {
            return _sqlExpressionFactory.ToWeeks(arguments[0]);
        }

        if (method == FromDays)
        {
            return _sqlExpressionFactory.ToDays(arguments[0]);
        }

        if (method == FromHours)
        {
            return _sqlExpressionFactory.ToHours(arguments[0]);
        }

        if (method == FromMinutes)
        {
            return _sqlExpressionFactory.ToMinutes(arguments[0]);
        }

        if (method == FromSeconds)
        {
            return _sqlExpressionFactory.ToSeconds(arguments[0]);
        }

        if (method == FromMilliseconds)
        {
            return _sqlExpressionFactory.ToMilliseconds(arguments[0]);
        }

        return null;
    }
}
