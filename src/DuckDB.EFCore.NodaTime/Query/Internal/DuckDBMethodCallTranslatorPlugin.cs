using DuckDB.EFCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

/// <summary>
///     Provides method call translators for NodaTime expressions.
/// </summary>
public class DuckDBMethodCallTranslatorPlugin : IMethodCallTranslatorPlugin
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBMethodCallTranslatorPlugin" /> class.
    /// </summary>
    public DuckDBMethodCallTranslatorPlugin(
        ISqlExpressionFactory sqlExpressionFactory,
        IRelationalTypeMappingSource typeMappingSource)
    {
        Translators =
        [
            new DuckDBLocalDateMethodTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory),
            new DuckDBNodaTimeLocalDateMethodCallTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBLocalTimeMethodCallTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBOffsetTimeMethodCallTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBLocalDateTimeMethodCallTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBInstantMethodCallTranslator(sqlExpressionFactory, typeMappingSource),
            new DuckDBPeriodMethodCallTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource)
        ];
    }

    /// <inheritdoc />
    public IEnumerable<IMethodCallTranslator> Translators { get; }
}
