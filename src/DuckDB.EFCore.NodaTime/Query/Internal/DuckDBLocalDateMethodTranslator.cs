using DuckDB.EFCore.Query.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using NodaTime;
using System.Reflection;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

public class DuckDBLocalDateMethodTranslator : IMethodCallTranslator
{
    private static readonly MethodInfo Plus = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.Plus), [typeof(Period)])!;
    private static readonly MethodInfo Minus = typeof(LocalDate).GetRuntimeMethod(nameof(LocalDate.Minus), [typeof(Period)])!;
    
    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;

    public DuckDBLocalDateMethodTranslator(DuckDBSqlExpressionFactory sqlExpressionFactory)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
    }

    public SqlExpression? Translate(
        SqlExpression? instance,
        MethodInfo method,
        IReadOnlyList<SqlExpression> arguments,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (method == Minus && instance is not null)
        {
            return _sqlExpressionFactory.Subtract(instance, arguments[0], instance.TypeMapping);
        }
        
        if (method == Plus && instance is not null)
        {
            return _sqlExpressionFactory.DateAdd(instance, arguments[0]);
        }
        
        return null;
    }
}
