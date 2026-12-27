using NodaTime;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public class LocalDateTimeTranslationsTest : QueryTestBase<NodaTimeTranslationFixture>
{
    public LocalDateTimeTranslationsTest(NodaTimeTranslationFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Subtract_LocalDateTime(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusDays(value.Id) - value.DateTime == Period.FromDays(value.Id))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE (date_add(n."DateTime", to_days(n."Id")) - n."DateTime") = to_days(n."Id")
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Year(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Year == 2024)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE year(n."DateTime") = 2024
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Month(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Month == 1)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE month(n."DateTime") = 1
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Day(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Day == 2)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE day(n."DateTime") = 2
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task DayOfYear(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.DayOfYear == 2)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE dayofyear(n."DateTime") = 2
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Hour(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Hour == 12)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE hour(n."DateTime") = 12
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Minute(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Minute == 30)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE minute(n."DateTime") = 30
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Second(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Second == 45)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE second(n."DateTime") = 45
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Date(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Date == new LocalDate(2024, 1, 2))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE CAST(n."DateTime" AS DATE) = DATE '2024-01-02'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task TimeOfDay(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.TimeOfDay == new LocalTime(12, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE CAST(n."DateTime" AS TIME) = TIME '12:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusDays(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusDays(1) == new LocalDateTime(2024, 1, 3, 12, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_days(1)) = TIMESTAMP_NS '2024-01-03 12:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusYears(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusYears(1) == new LocalDateTime(2025, 1, 2, 12, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_years(1)) = TIMESTAMP_NS '2025-01-02 12:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusMonths(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusMonths(1) == new LocalDateTime(2024, 2, 2, 12, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_months(1)) = TIMESTAMP_NS '2024-02-02 12:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusWeeks(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusWeeks(1) == new LocalDateTime(2024, 1, 9, 12, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_weeks(1)) = TIMESTAMP_NS '2024-01-09 12:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusHours(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusHours(1) == new LocalDateTime(2024, 1, 2, 13, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_hours(1)) = TIMESTAMP_NS '2024-01-02 13:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusMinutes(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusMinutes(1) == new LocalDateTime(2024, 1, 2, 12, 31, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_minutes(1)) = TIMESTAMP_NS '2024-01-02 12:31:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusSeconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusSeconds(1) == new LocalDateTime(2024, 1, 2, 12, 30, 46))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_seconds(1)) = TIMESTAMP_NS '2024-01-02 12:30:46'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusMilliseconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.PlusMilliseconds(1) == new LocalDateTime(2024, 1, 2, 12, 30, 45, 1))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_milliseconds(1)) = TIMESTAMP_NS '2024-01-02 12:30:45.001'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task MinusHours(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Minus(Period.FromHours(value.Id)) == new LocalDateTime(2024, 1, 2, 11, 30, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE (n."DateTime" - to_hours(CAST(n."Id" AS BIGINT))) = TIMESTAMP_NS '2024-01-02 11:30:45'
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task PlusPeriod(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.DateTime.Plus(Period.FromMinutes(value.Id * 30))
                == new LocalDateTime(2024, 1, 2, 13, 0, 45))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE date_add(n."DateTime", to_minutes(CAST(n."Id" * 30 AS BIGINT))) = TIMESTAMP_NS '2024-01-02 13:00:45'
            """);
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
}
