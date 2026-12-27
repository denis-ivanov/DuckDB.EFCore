using DuckDB.EFCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage;

namespace DuckDB.EFCore.NodaTime.Query.Internal;

/// <summary>
///     Provides member translators for NodaTime expressions.
/// </summary>
public class DuckDBMemberTranslatorPlugin : IMemberTranslatorPlugin
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBMemberTranslatorPlugin" /> class.
    /// </summary>
    public DuckDBMemberTranslatorPlugin(
        ISqlExpressionFactory sqlExpressionFactory,
        IRelationalTypeMappingSource typeMappingSource)
    {
        Translators =
        [
            new DuckDBLocalDateMemberTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBLocalTimeMemberTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBOffsetTimeMemberTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBLocalDateTimeMemberTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource),
            new DuckDBInstantMemberTranslator(sqlExpressionFactory, typeMappingSource),
            new DuckDBPeriodMemberTranslator((DuckDBSqlExpressionFactory)sqlExpressionFactory, typeMappingSource)
        ];
    }

    /// <inheritdoc />
    public IEnumerable<IMemberTranslator> Translators { get; }
}
