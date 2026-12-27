using NodaTime;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public class LocalTimeTranslationsTest : QueryTestBase<NodaTimeTranslationFixture>
{
    public LocalTimeTranslationsTest(NodaTimeTranslationFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Hour(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.Hour == 12)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE hour(n."Time") = 12
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Minute(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.Minute == 30)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE minute(n."Time") = 30
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Second(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.Second == 45)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE second(n."Time") = 45
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusHours(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.PlusHours(1) == new LocalTime(13, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Time", to_hours(1)) = TIME '13:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusMinutes(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.PlusMinutes(1) == new LocalTime(12, 31, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Time", to_minutes(1)) = TIME '12:31:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusSeconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.PlusSeconds(1) == new LocalTime(12, 30, 46))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Time", to_seconds(1)) = TIME '12:30:46'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusMilliseconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.PlusMilliseconds(1) == new LocalTime(12, 30, 45, 1))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Time", to_milliseconds(1)) = TIME '12:30:45.001'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task MinusMinutes(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.Minus(Period.FromMinutes(value.Id * 30)) == new LocalTime(12, 0, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE (n."Time" - to_minutes(CAST(n."Id" * 30 AS BIGINT))) = TIME '12:00:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusPeriod(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Time.Plus(Period.FromSeconds(value.Id * 15)) == new LocalTime(12, 31, 0))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE (n."Time" + to_seconds(CAST(n."Id" * 15 AS BIGINT))) = TIME '12:31:00'
            """);
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
}
