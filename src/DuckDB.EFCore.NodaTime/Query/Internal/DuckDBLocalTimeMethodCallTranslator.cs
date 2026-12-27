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
///     Translates method calls on NodaTime <see cref="LocalTime" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBLocalTimeMethodCallTranslator : IMethodCallTranslator
{
    private static readonly MethodInfo Plus = typeof(LocalTime).GetRuntimeMethod(nameof(LocalTime.Plus), [typeof(Period)])!;
    private static readonly MethodInfo PlusHours = typeof(LocalTime).GetRuntimeMethod(nameof(LocalTime.PlusHours), [typeof(long)])!;
    private static readonly MethodInfo PlusMinutes = typeof(LocalTime).GetRuntimeMethod(nameof(LocalTime.PlusMinutes), [typeof(long)])!;
    private static readonly MethodInfo PlusSeconds = typeof(LocalTime).GetRuntimeMethod(nameof(LocalTime.PlusSeconds), [typeof(long)])!;
    private static readonly MethodInfo PlusMilliseconds = typeof(LocalTime).GetRuntimeMethod(nameof(LocalTime.PlusMilliseconds), [typeof(long)])!;
    private static readonly MethodInfo Minus = typeof(LocalTime).GetRuntimeMethod(nameof(LocalTime.Minus), [typeof(Period)])!;
    
    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBLocalTimeMethodCallTranslator" /> class.
    /// </summary>
    public DuckDBLocalTimeMethodCallTranslator(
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
        if (instance == null)
        {
            return null;
        }

        if (method == Plus)
        {
            return _sqlExpressionFactory.Add(instance, arguments[0], instance.TypeMapping);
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
