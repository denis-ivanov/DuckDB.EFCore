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
///     Translates members of NodaTime <see cref="LocalTime" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBLocalTimeMemberTranslator : IMemberTranslator
{
    private static readonly PropertyInfo Hour = typeof(LocalTime).GetProperty(nameof(LocalTime.Hour))!;
    private static readonly PropertyInfo Minute = typeof(LocalTime).GetProperty(nameof(LocalTime.Minute))!;
    private static readonly PropertyInfo Second = typeof(LocalTime).GetProperty(nameof(LocalTime.Second))!;
    
    private readonly DuckDBSqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBLocalTimeMemberTranslator" /> class.
    /// </summary>
    public DuckDBLocalTimeMemberTranslator(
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

        return null;
    }
}
