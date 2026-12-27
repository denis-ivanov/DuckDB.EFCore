using NodaTime;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public class LocalDateTranslationsTest : QueryTestBase<NodaTimeTranslationFixture>
{
    public LocalDateTranslationsTest(NodaTimeTranslationFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Year(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.Year == 2024)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE year(n."Date") = 2024
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Month(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.Month == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE month(n."Date") = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Day(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.Day == 2)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE day(n."Date") = 2
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task DayOfYear(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.DayOfYear == 2)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE dayofyear(n."Date") = 2
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task DayOfWeek(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.DayOfWeek == IsoDayOfWeek.Tuesday)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE dayofweek(n."Date") = 2
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusDays(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.PlusDays(1) == new LocalDate(2024, 1, 3))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Date", to_days(1)) = DATE '2024-01-03'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusYears(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.PlusYears(1) == new LocalDate(2025, 1, 2))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Date", to_years(1)) = DATE '2025-01-02'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusMonths(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.PlusMonths(1) == new LocalDate(2024, 2, 2))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Date", to_months(1)) = DATE '2024-02-02'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task MinusMonths(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.Minus(Period.FromMonths(value.Id)) == new LocalDate(2023, 12, 2))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE (n."Date" - to_months(n."Id")) = DATE '2023-12-02'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusWeeks(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.PlusWeeks(1) == new LocalDate(2024, 1, 9))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Date", to_weeks(1)) = DATE '2024-01-09'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusPeriod(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Date.Plus(Period.FromMonths(value.Id)) == new LocalDate(2024, 2, 2))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."Date", to_months(n."Id")) = DATE '2024-02-02'
            """);
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
}
