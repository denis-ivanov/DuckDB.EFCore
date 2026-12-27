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
///     Translates members of NodaTime <see cref="Period" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBPeriodMemberTranslator : IMemberTranslator
{
    private static readonly PropertyInfo Years = typeof(Period).GetRuntimeProperty(nameof(Period.Years))!;
    private static readonly PropertyInfo Months = typeof(Period).GetRuntimeProperty(nameof(Period.Months))!;
    private static readonly PropertyInfo Days = typeof(Period).GetRuntimeProperty(nameof(Period.Days))!;
    private static readonly PropertyInfo Hours = typeof(Period).GetRuntimeProperty(nameof(Period.Hours))!;
    private static readonly PropertyInfo Minutes = typeof(Period).GetRuntimeProperty(nameof(Period.Minutes))!;
    private static readonly PropertyInfo Seconds = typeof(Period).GetRuntimeProperty(nameof(Period.Seconds))!;
    private static readonly PropertyInfo Milliseconds = typeof(Period).GetRuntimeProperty(nameof(Period.Milliseconds))!;

    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBPeriodMemberTranslator" /> class.
    /// </summary>
    public DuckDBPeriodMemberTranslator(
        DuckDBSqlExpressionFactory sqlExpressionFactory,
        IRelationalTypeMappingSource typeMappingSource)
    {
        _sqlExpressionFactory = sqlExpressionFactory;
        _typeMappingSource = typeMappingSource;
    }

    /// <inheritdoc />
    public SqlExpression? Translate(
        SqlExpression? instance,
        MemberInfo member,
        Type returnType,
        IDiagnosticsLogger<DbLoggerCategory.Query> logger)
    {
        if (member == Years)
        {
            return _sqlExpressionFactory.Year(instance);
        }

        if (member == Months)
        {
            return _sqlExpressionFactory.Month(instance);
        }

        if (member == Days)
        {
            return _sqlExpressionFactory.Day(instance);
        }

        if (member == Hours)
        {
            return _sqlExpressionFactory.Hour(instance);
        }

        if (member == Minutes)
        {
            return _sqlExpressionFactory.Minute(instance);
        }

        if (member == Seconds)
        {
            return _sqlExpressionFactory.Second(instance);
        }

        return null;
    }
}
