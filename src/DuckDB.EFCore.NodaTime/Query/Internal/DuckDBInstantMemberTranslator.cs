using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using System.Reflection;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

/// <summary>
///     Translates members of NodaTime <see cref="Instant" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBInstantMemberTranslator : IMemberTranslator
{
    private readonly ISqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBInstantMemberTranslator" /> class.
    /// </summary>
    public DuckDBInstantMemberTranslator(
        ISqlExpressionFactory sqlExpressionFactory,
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
        if (instance is not null || member.DeclaringType != typeof(Instant))
        {
            return null;
        }

        var value = member.Name switch
        {
            nameof(Instant.MinValue) => Instant.MinValue,
            nameof(Instant.MaxValue) => Instant.MaxValue,
            _ => (Instant?)null
        };

        return value is null
            ? null
            : _sqlExpressionFactory.Constant(value.Value, _typeMappingSource.FindMapping(typeof(Instant)));
    }
}
