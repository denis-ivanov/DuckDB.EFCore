using DuckDB.EFCore.Infrastructure;
using DuckDB.EFCore.NodaTime.Extensions;
using Microsoft.EntityFrameworkCore.TestUtilities;
using Microsoft.Extensions.DependencyInjection;
using NodaTime;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public sealed class NodaTimeTranslationFixture : QueryFixtureBase<NodaTimeTranslationContext>, ITestSqlLoggerFactory
{
    private NodaTimeTranslationData? _expectedData;

    protected override string StoreName
        => "NodaTimeTranslationQueryTest";

    protected override ITestStoreFactory TestStoreFactory
        => DuckDBTestStoreFactory.Instance;

    protected override IServiceCollection AddServices(IServiceCollection serviceCollection)
        => base.AddServices(serviceCollection).AddEntityFrameworkDuckDBNodaTime();

    public override DbContextOptionsBuilder AddOptions(DbContextOptionsBuilder builder)
    {
        var optionsBuilder = base.AddOptions(builder);
        new DuckDBDbContextOptionsBuilder(optionsBuilder).UseNodaTime();

        return optionsBuilder;
    }

    protected override Task SeedAsync(NodaTimeTranslationContext context)
    {
        context.Values.Add(NodaTimeTranslationData.CreateValue());
        return context.SaveChangesAsync();
    }

    public override ISetSource GetExpectedData()
        => _expectedData ??= new NodaTimeTranslationData();

    public override IReadOnlyDictionary<Type, object> EntitySorters
        => new Dictionary<Type, object>
        {
            [typeof(NodaTimeTranslationValue)] = (Func<object, object?>)(entity => ((NodaTimeTranslationValue)entity).Id)
        };

    public override IReadOnlyDictionary<Type, object> EntityAsserters
        => new Dictionary<Type, object>
        {
            [typeof(NodaTimeTranslationValue)] = (Action<object, object>)((expected, actual) =>
            {
                var expectedValue = (NodaTimeTranslationValue)expected;
                var actualValue = (NodaTimeTranslationValue)actual;

                Assert.Equal(expectedValue.Id, actualValue.Id);
                Assert.Equal(expectedValue.Date, actualValue.Date);
                Assert.Equal(expectedValue.Time, actualValue.Time);
                Assert.Equal(expectedValue.OffsetTime, actualValue.OffsetTime);
                Assert.Equal(expectedValue.DateTime, actualValue.DateTime);
                Assert.Equal(expectedValue.Instant, actualValue.Instant);
                Assert.Equal(expectedValue.Period, actualValue.Period);
            })
        };

    public TestSqlLoggerFactory TestSqlLoggerFactory
        => (TestSqlLoggerFactory)ListLoggerFactory;
}

internal sealed class NodaTimeTranslationData : ISetSource
{
    public static readonly NodaTimeTranslationValue Value = CreateValue();

    public static NodaTimeTranslationValue CreateValue()
        => new()
        {
            Id = 1,
            Date = new LocalDate(2024, 1, 2),
            Time = new LocalTime(12, 30, 45),
            OffsetTime = new OffsetTime(new LocalTime(13, 40, 0), Offset.FromHours(2)),
            DateTime = new LocalDateTime(2024, 1, 2, 12, 30, 45),
            Instant = Instant.FromUtc(2024, 1, 2, 12, 30, 45),
            Period = Period.FromDays(3) + Period.FromHours(4) + Period.FromSeconds(5) + Period.FromMilliseconds(500)
        };

    public IQueryable<TEntity> Set<TEntity>()
        where TEntity : class
        => typeof(TEntity) == typeof(NodaTimeTranslationValue)
            ? (IQueryable<TEntity>)(object)new[] { Value }.AsQueryable()
            : throw new InvalidOperationException($"No test data is defined for entity type '{typeof(TEntity)}'.");
}