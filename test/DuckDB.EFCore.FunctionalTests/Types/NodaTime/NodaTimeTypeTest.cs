using DuckDB.EFCore.NodaTime.Extensions;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using NodaTime;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Types.NodaTime;

public class LocalDateTypeTest : RelationalTypeTestBase<LocalDate, LocalDateTypeTest.LocalDateTypeFixture>
{
    public LocalDateTypeTest(LocalDateTypeFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task ExecuteUpdate_within_json_to_nonjson_column()
        => base.ExecuteUpdate_within_json_to_nonjson_column();

    public class LocalDateTypeFixture : RelationalTypeFixtureBase<LocalDate>
    {
        public override LocalDate Value { get; } = new(2020, 1, 5);
        public override LocalDate OtherValue { get; } = new(2022, 5, 3);

        protected override ITestStoreFactory TestStoreFactory => NodaTimeTestStoreFactory.Instance;
    }
}

public class LocalTimeTypeTest : RelationalTypeTestBase<LocalTime, LocalTimeTypeTest.LocalTimeTypeFixture>
{
    public LocalTimeTypeTest(LocalTimeTypeFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task ExecuteUpdate_within_json_to_nonjson_column()
        => base.ExecuteUpdate_within_json_to_nonjson_column();

    public class LocalTimeTypeFixture : RelationalTypeFixtureBase<LocalTime>
    {
        public override LocalTime Value { get; } = new(12, 30, 45, 123);
        public override LocalTime OtherValue { get; } = new(14, 0, 0, 456);

        protected override ITestStoreFactory TestStoreFactory => NodaTimeTestStoreFactory.Instance;
    }
}

public class OffsetTimeTypeTest : RelationalTypeTestBase<OffsetTime, OffsetTimeTypeTest.OffsetTimeTypeFixture>
{
    public OffsetTimeTypeTest(OffsetTimeTypeFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task ExecuteUpdate_within_json_to_nonjson_column()
        => base.ExecuteUpdate_within_json_to_nonjson_column();

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Primitive_collection_in_query()
        => base.Primitive_collection_in_query();

    public class OffsetTimeTypeFixture : RelationalTypeFixtureBase<OffsetTime>
    {
        public override OffsetTime Value { get; } = new(new LocalTime(12, 30, 45, 123), Offset.FromHours(2));
        public override OffsetTime OtherValue { get; } = new(new LocalTime(14, 0, 0, 456), Offset.FromHours(-5));

        protected override ITestStoreFactory TestStoreFactory => NodaTimeTestStoreFactory.Instance;

        protected override async Task SeedAsync(DbContext context)
        {
            context.Set<TypeEntity<OffsetTime>>().Add(
                new TypeEntity<OffsetTime> { Id = 1, Value = Value, OtherValue = OtherValue, ArrayValue = [] });
            await context.SaveChangesAsync();
            context.Set<TypeEntity<OffsetTime>>().Add(
                new TypeEntity<OffsetTime> { Id = 2, Value = OtherValue, OtherValue = Value, ArrayValue = [] });
            await context.SaveChangesAsync();

            context.Set<JsonTypeEntity<OffsetTime>>().Add(
                new JsonTypeEntity<OffsetTime>
                {
                    Id = 1,
                    Value = Value,
                    OtherValue = OtherValue,
                    JsonContainer = new JsonContainer<OffsetTime> { Value = Value, OtherValue = OtherValue }
                });
            await context.SaveChangesAsync();
            context.Set<JsonTypeEntity<OffsetTime>>().Add(
                new JsonTypeEntity<OffsetTime>
                {
                    Id = 2,
                    Value = OtherValue,
                    OtherValue = Value,
                    JsonContainer = new JsonContainer<OffsetTime> { Value = OtherValue, OtherValue = Value }
                });
            await context.SaveChangesAsync();
        }
    }
}

public class LocalDateTimeTypeTest : RelationalTypeTestBase<LocalDateTime, LocalDateTimeTypeTest.LocalDateTimeTypeFixture>
{
    public LocalDateTimeTypeTest(LocalDateTimeTypeFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task ExecuteUpdate_within_json_to_nonjson_column()
        => base.ExecuteUpdate_within_json_to_nonjson_column();

    public class LocalDateTimeTypeFixture : RelationalTypeFixtureBase<LocalDateTime>
    {
        public override LocalDateTime Value { get; } = new(2020, 1, 5, 12, 30, 45, 123);
        public override LocalDateTime OtherValue { get; } = new(2022, 5, 3, 14, 0, 0, 456);

        protected override ITestStoreFactory TestStoreFactory => NodaTimeTestStoreFactory.Instance;
    }
}

public class InstantTypeTest : RelationalTypeTestBase<Instant, InstantTypeTest.InstantTypeFixture>
{
    public InstantTypeTest(InstantTypeFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact]
    public override Task Equality_in_query_with_constant()
        => base.Equality_in_query_with_constant();

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task ExecuteUpdate_within_json_to_nonjson_column()
        => base.ExecuteUpdate_within_json_to_nonjson_column();

    public class InstantTypeFixture : RelationalTypeFixtureBase<Instant>
    {
        public override Instant Value { get; } = Instant.FromUtc(2020, 1, 5, 12, 30, 45).Plus(Duration.FromMilliseconds(123));
        public override Instant OtherValue { get; } = Instant.FromUtc(2022, 5, 3, 14, 0, 0).Plus(Duration.FromMilliseconds(456));

        protected override ITestStoreFactory TestStoreFactory => NodaTimeTestStoreFactory.Instance;
    }
}

public class PeriodTypeTest : RelationalTypeTestBase<Period, PeriodTypeTest.PeriodTypeFixture>
{
    public PeriodTypeTest(PeriodTypeFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task ExecuteUpdate_within_json_to_nonjson_column()
        => base.ExecuteUpdate_within_json_to_nonjson_column();

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Primitive_collection_in_query()
        => base.Primitive_collection_in_query();

    public class PeriodTypeFixture : RelationalTypeFixtureBase<Period>
    {
        public override Period Value { get; } = Period.FromMonths(14)
            + Period.FromDays(25)
            + Period.FromSeconds(3_661)
            + Period.FromTicks(1_234_560);

        public override Period OtherValue { get; } = Period.FromMonths(-3)
            + Period.FromDays(-5)
            + Period.FromSeconds(-123)
            + Period.FromTicks(-4_560);

        protected override ITestStoreFactory TestStoreFactory => NodaTimeTestStoreFactory.Instance;

        protected override async Task SeedAsync(DbContext context)
        {
            context.Set<TypeEntity<Period>>().Add(
                new TypeEntity<Period> { Id = 1, Value = Value, OtherValue = OtherValue, ArrayValue = [] });
            await context.SaveChangesAsync();
            context.Set<TypeEntity<Period>>().Add(
                new TypeEntity<Period> { Id = 2, Value = OtherValue, OtherValue = Value, ArrayValue = [] });
            await context.SaveChangesAsync();

            context.Set<JsonTypeEntity<Period>>().Add(
                new JsonTypeEntity<Period>
                {
                    Id = 1,
                    Value = Value,
                    OtherValue = OtherValue,
                    JsonContainer = new JsonContainer<Period> { Value = Value, OtherValue = OtherValue }
                });
            await context.SaveChangesAsync();
            context.Set<JsonTypeEntity<Period>>().Add(
                new JsonTypeEntity<Period>
                {
                    Id = 2,
                    Value = OtherValue,
                    OtherValue = Value,
                    JsonContainer = new JsonContainer<Period> { Value = OtherValue, OtherValue = Value }
                });
            await context.SaveChangesAsync();
        }
    }
}

public class NodaTimeTestStoreFactory : DuckDBTestStoreFactory
{
    public new static NodaTimeTestStoreFactory Instance { get; } = new();

    public override IServiceCollection AddProviderServices(IServiceCollection serviceCollection)
        => base.AddProviderServices(serviceCollection).AddEntityFrameworkDuckDBNodaTime();
}
