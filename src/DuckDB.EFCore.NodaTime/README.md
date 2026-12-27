# DuckDB.EFCore.NodaTime

NodaTime support for Entity Framework Core with DuckDB. The package provides relational type mappings, value converters, JSON value reader/writers, SQL literals, compiled-model code literals, and query translators for NodaTime values.

## Installation and configuration

Install `DuckDB.EFCore.NodaTime` using the version that matches `DuckDB.EFCore`, then configure the provider with `UseNodaTime`:

```csharp
using DuckDB.EFCore.Extensions;
using DuckDB.EFCore.NodaTime.Extensions;

optionsBuilder.UseDuckDB(
    connectionString,
    duckDB => duckDB.UseNodaTime());
```

When using a custom internal service provider, register the NodaTime services with `AddEntityFrameworkDuckDBNodaTime()` on the service collection.

## Default CLR mappings

| NodaTime CLR type | Default DuckDB type | Notes |
| --- | --- | --- |
| `LocalDate` | `DATE` | Calendar date. |
| `LocalTime` | `TIME` | Microsecond precision. |
| `OffsetTime` | `TIMETZ` | Local time and UTC offset, to microsecond precision. |
| `LocalDateTime` | `TIMESTAMP_NS` | The default mapping uses the nanosecond-precision DuckDB type. |
| `Instant` | `TIMESTAMPTZ` | Absolute UTC instant, to microsecond precision; no time-zone identifier is stored. |
| `Period` | `INTERVAL` | DuckDB's months, days, and microseconds representation. |

`LocalDateTime` can also be explicitly mapped to `TIMESTAMP`, `TIMESTAMP_MS`, or `TIMESTAMP_S`. `Instant` can be explicitly mapped to `TIMESTAMPTZ_NS`. The plugin also recognizes `TIME WITHOUT TIME ZONE`, `TIME WITH TIME ZONE`, `TIMESTAMP WITHOUT TIME ZONE`, `TIMESTAMP WITH TIME ZONE`, and `DATETIME` aliases, as well as `TIME_NS`.

Specify a store type on a property to select a non-default precision, for example:

```csharp
modelBuilder.Entity<Event>()
    .Property(value => value.CreatedAt)
    .HasColumnType("TIMESTAMP_MS");
```

## Query translations

The provider translates common date/time components for `LocalDate`, `LocalTime`, `OffsetTime`, and `LocalDateTime`; `LocalDateTime.Date` and `LocalDateTime.TimeOfDay`; and the year/month/day/time components of `Period`. It also translates date/time arithmetic methods that add or subtract periods and supported calendar or clock units, `Period.From*` factories for years through milliseconds, and `Instant` Unix-time seconds/milliseconds conversions.

Unsupported NodaTime members and methods are not evaluated on the client inside a query predicate; they result in the usual EF Core translation exception.

## Precision and driver limitations

DuckDB.NET provider values used by this integration currently expose temporal values at microsecond precision. Therefore sub-microsecond precision cannot be preserved when reading or writing through the provider for `TIME_NS` and `TIMESTAMP_NS`, even though the corresponding NodaTime converters and JSON representations can express finer precision.

DuckDB.NET.Data.Full 2.0.1 does not support provider-specific reading of `TIMESTAMPTZ_NS` (the driver reports an unrecognized type). The mapping is registered, but runtime reads require driver support.

DuckDB intervals store months, days, and microseconds rather than NodaTime's separate period fields. Converting a `Period` combines years with months and weeks with days; precision finer than one microsecond is discarded.