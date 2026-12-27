using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;
using System.Reflection;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

/// <summary>
///     Translates method calls on NodaTime <see cref="Instant" /> values to DuckDB SQL expressions.
/// </summary>
public class DuckDBInstantMethodCallTranslator : IMethodCallTranslator
{
    private readonly ISqlExpressionFactory _sqlExpressionFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBInstantMethodCallTranslator" /> class.
    /// </summary>
    public DuckDBInstantMethodCallTranslator(
        ISqlExpressionFactory sqlExpressionFactory,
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
        if (method.DeclaringType != typeof(Instant))
        {
            return null;
        }

        if (instance is not null && arguments.Count == 0)
        {
            var multiplier = method.Name switch
            {
                nameof(Instant.ToUnixTimeSeconds) => 1d,
                nameof(Instant.ToUnixTimeMilliseconds) => 1_000d,
                _ => 0d
            };

            if (multiplier != 0d)
            {
                SqlExpression epoch = _sqlExpressionFactory.Function(
                    "epoch",
                    [instance],
                    nullable: true,
                    argumentsPropagateNullability: [true],
                    returnType: typeof(double),
                    typeMapping: _typeMappingSource.FindMapping(typeof(double)));

                if (multiplier != 1d)
                {
                    epoch = _sqlExpressionFactory.Multiply(epoch, _sqlExpressionFactory.Constant(multiplier));
                }

                var floor = _sqlExpressionFactory.Function(
                    "floor",
                    [epoch],
                    nullable: true,
                    argumentsPropagateNullability: [true],
                    returnType: typeof(double),
                    typeMapping: _typeMappingSource.FindMapping(typeof(double)));

                return _sqlExpressionFactory.Convert(floor, method.ReturnType, _typeMappingSource.FindMapping(method.ReturnType));
            }
        }

        if (instance is null && arguments.Count == 1 && method.Name == nameof(Instant.FromUnixTimeSeconds))
        {
            var seconds = _sqlExpressionFactory.Convert(
                arguments[0],
                typeof(double),
                _typeMappingSource.FindMapping(typeof(double)));

            return _sqlExpressionFactory.Function(
                "to_timestamp",
                [seconds],
                nullable: true,
                argumentsPropagateNullability: [true],
                returnType: typeof(Instant),
                typeMapping: _typeMappingSource.FindMapping(typeof(Instant)));
        }

        return null;
    }
}