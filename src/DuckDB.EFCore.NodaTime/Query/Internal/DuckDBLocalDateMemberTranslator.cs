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
///     Translates members of NodaTime <see cref="LocalDate" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBLocalDateMemberTranslator : IMemberTranslator
{
    private static readonly PropertyInfo Year = typeof(LocalDate).GetRuntimeProperty(nameof(LocalDate.Year))!;
    private static readonly PropertyInfo Month = typeof(LocalDate).GetRuntimeProperty(nameof(LocalDate.Month))!;
    private static readonly PropertyInfo Day = typeof(LocalDate).GetRuntimeProperty(nameof(LocalDate.Day))!;
    private static readonly PropertyInfo DayOfYear = typeof(LocalDate).GetRuntimeProperty(nameof(LocalDate.DayOfYear))!;
    private static readonly PropertyInfo DayOfWeek = typeof(LocalDate).GetRuntimeProperty(nameof(LocalDate.DayOfWeek))!;

    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBLocalDateMemberTranslator" /> class.
    /// </summary>
    public DuckDBLocalDateMemberTranslator(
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
        if (instance is null || member.DeclaringType != typeof(LocalDate))
        {
            return null;
        }

        if (member == Year)
        {
            return _sqlExpressionFactory.Year(instance);
        }

        if (member == Month)
        {
            return _sqlExpressionFactory.Month(instance);
        }

        if (member == Day)
        {
            return _sqlExpressionFactory.Day(instance);
        }

        if (member == DayOfYear)
        {
            return _sqlExpressionFactory.DayOfYear(instance);
        }

        if (member == DayOfWeek)
        {
            return _sqlExpressionFactory.DayOfWeek(instance);
        }
        
        return null;
    }
}
