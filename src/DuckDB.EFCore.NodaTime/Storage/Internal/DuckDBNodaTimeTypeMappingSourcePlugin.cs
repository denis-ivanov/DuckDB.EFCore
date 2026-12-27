using Microsoft.EntityFrameworkCore.Storage;
using NodaTime;

namespace DuckDB.EFCore.NodaTime.Storage.Internal;

/// <summary>
///     Resolves relational type mappings for NodaTime CLR types and DuckDB temporal store types.
/// </summary>
public class DuckDBNodaTimeTypeMappingSourcePlugin : IRelationalTypeMappingSourcePlugin
{
    private readonly Dictionary<string, RelationalTypeMapping> _mappingsByName;
    private readonly Dictionary<Type, RelationalTypeMapping> _mappingsByClrType;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DuckDBNodaTimeTypeMappingSourcePlugin" /> class.
    /// </summary>
    public DuckDBNodaTimeTypeMappingSourcePlugin()
    {
        _mappingsByName = new Dictionary<string, RelationalTypeMapping>(StringComparer.OrdinalIgnoreCase)
        {
            ["INTERVAL"] = DuckDBIntervalTypeMapping.Default,
            ["DATE"] = DuckDBDateTypeMapping.Default,
            ["TIME"] = DuckDBTimeTypeMapping.Default,
            ["TIME WITHOUT TIME ZONE"] = DuckDBTimeTypeMapping.Default,
            ["TIMETZ"] = DuckDBTimeTzTypeMapping.Default,
            ["TIME WITH TIME ZONE"] = DuckDBTimeTzTypeMapping.Default,
            ["TIME_NS"] = DuckDBTimeNsTypeMapping.Default,
            ["TIMESTAMP_NS"] = DuckDBTimestampNsTypeMapping.Default,
            ["TIMESTAMP"] = DuckDBTimestampTypeMapping.Default,
            ["DATETIME"] = DuckDBTimestampTypeMapping.Default,
            ["TIMESTAMP WITHOUT TIME ZONE"] = DuckDBTimestampTypeMapping.Default,
            ["TIMESTAMP_MS"] = DuckDBTimestampMsTypeMapping.Default,
            ["TIMESTAMP_S"] = DuckDBTimestampSTypeMapping.Default,
            ["TIMESTAMPTZ"] = DuckDBTimestampTzTypeMapping.Default,
            ["TIMESTAMP WITH TIME ZONE"] = DuckDBTimestampTzTypeMapping.Default,
            ["TIMESTAMPTZ_NS"] = DuckDBTimestampTzNsTypeMapping.Default
        };

        _mappingsByClrType = new Dictionary<Type, RelationalTypeMapping>
        {
            [typeof(Period)] = DuckDBIntervalTypeMapping.Default,
            [typeof(LocalDate)] = DuckDBDateTypeMapping.Default,
            [typeof(LocalTime)] = DuckDBTimeTypeMapping.Default,
            [typeof(OffsetTime)] = DuckDBTimeTzTypeMapping.Default,
            [typeof(LocalDateTime)] = DuckDBTimestampNsTypeMapping.Default,
            [typeof(Instant)] = DuckDBTimestampTzTypeMapping.Default
        };
    }

    /// <inheritdoc />
    public RelationalTypeMapping? FindMapping(in RelationalTypeMappingInfo mappingInfo)
    {
        if (!string.IsNullOrWhiteSpace(mappingInfo.StoreTypeNameBase) && _mappingsByName.TryGetValue(mappingInfo.StoreTypeNameBase, out var mapping) ||
            !string.IsNullOrWhiteSpace(mappingInfo.StoreTypeName) && _mappingsByName.TryGetValue(mappingInfo.StoreTypeName, out mapping) ||
            mappingInfo.ClrType != null && _mappingsByClrType.TryGetValue(mappingInfo.ClrType, out mapping))
        {
            return mapping;
        }

        return null;
    }
}
