using NodaTime;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public class PeriodTranslationsTest : QueryTestBase<NodaTimeTranslationFixture>
{
    public PeriodTranslationsTest(NodaTimeTranslationFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Years(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Period.Years == 0)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE year(n."Period") = 0
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Months(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Period.Months == 0)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE month(n."Period") = 0
            """);
    }

    [Fact]
    public async Task Weeks_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        await AssertTranslationFailed(() => context.Values.Where(value => value.Period.Weeks == 0).ToListAsync());
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Days(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Period.Days == 3)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE day(n."Period") = 3
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Hours(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Period.Hours == 4)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE hour(n."Period") = 4
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Minutes(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Period.Minutes == 0)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE minute(n."Period") = 0
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Seconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Period.Seconds == 5)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE second(n."Period") = 5
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromYears(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromYears(value.Id).Years == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE year(to_years(n."Id")) = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromMonths(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromMonths(value.Id).Months == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE month(to_months(n."Id")) = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromWeeks(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromWeeks(value.Id).Hours == 0)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE hour(to_weeks(n."Id")) = 0
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromDays(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromDays(value.Id).Days == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE day(to_days(n."Id")) = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromHours(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromHours(value.Id).Hours == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE hour(to_hours(CAST(n."Id" AS BIGINT))) = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromMinutes(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromMinutes(value.Id).Minutes == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE minute(to_minutes(CAST(n."Id" AS BIGINT))) = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromSeconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromSeconds(value.Id).Seconds == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE second(to_seconds(CAST(n."Id" AS BIGINT))) = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromMilliseconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Period.FromMilliseconds(value.Id).Seconds == 0)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE second(to_milliseconds(CAST(n."Id" AS BIGINT))) = 0
            """);
    }

    [Fact]
    public async Task Milliseconds_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        await AssertTranslationFailed(() => context.Values.Where(value => value.Period.Milliseconds == 0).ToListAsync());
    }

    [Fact]
    public async Task Nanoseconds_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        await AssertTranslationFailed(() => context.Values.Where(value => value.Period.Nanoseconds == 0).ToListAsync());
    }

    [Fact]
    public async Task Ticks_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        await AssertTranslationFailed(() => context.Values.Where(value => value.Period.Ticks == 0).ToListAsync());
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
}
