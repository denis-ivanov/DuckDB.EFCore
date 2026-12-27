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
///     Translates members of NodaTime <see cref="LocalDateTime" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBLocalDateTimeMemberTranslator : IMemberTranslator
{
    private static readonly PropertyInfo Year = typeof(LocalDateTime).GetRuntimeProperty(nameof(LocalDateTime.Year))!;
    private static readonly PropertyInfo Month = typeof(LocalDateTime).GetRuntimeProperty(nameof(LocalDateTime.Month))!;
    private static readonly PropertyInfo Day = typeof(LocalDateTime).GetRuntimeProperty(nameof(LocalDateTime.Day))!;
    private static readonly PropertyInfo DayOfYear = typeof(LocalDateTime).GetRuntimeProperty(nameof(LocalDateTime.DayOfYear))!;
    private static readonly PropertyInfo Hour = typeof(LocalDateTime).GetRuntimeProperty(nameof(LocalDateTime.Hour))!;
    private static readonly PropertyInfo Minute = typeof(LocalDateTime).GetRuntimeProperty(nameof(LocalDateTime.Minute))!;
    private static readonly PropertyInfo Second = typeof(LocalDateTime).GetRuntimeProperty(nameof(LocalDateTime.Second))!;

    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBLocalDateTimeMemberTranslator" /> class.
    /// </summary>
    public DuckDBLocalDateTimeMemberTranslator(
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
        if (member == Year && instance is not null)
        {
            return _sqlExpressionFactory.Year(instance);
        }

        if (member == Month && instance is not null)
        {
            return _sqlExpressionFactory.Month(instance);
        }

        if (member == Day && instance is not null)
        {
            return _sqlExpressionFactory.Day(instance);
        }

        if (member == DayOfYear && instance is not null)
        {
            return _sqlExpressionFactory.DayOfYear(instance);
        }

        if (member == Hour && instance is not null)
        {
            return _sqlExpressionFactory.Hour(instance);
        }

        if (member == Minute && instance is not null)
        {
            return _sqlExpressionFactory.Minute(instance);
        }

        if (member == Second && instance is not null)
        {
            return _sqlExpressionFactory.Second(instance);
        }

        if (member.Name is nameof(LocalDateTime.Date) or nameof(LocalDateTime.TimeOfDay))
        {
            return _sqlExpressionFactory.Convert(instance, returnType, _typeMappingSource.FindMapping(returnType));
        }

        return null;
    }
}
