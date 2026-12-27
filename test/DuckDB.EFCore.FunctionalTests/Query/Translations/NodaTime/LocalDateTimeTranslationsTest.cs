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

    [Fact]
    public async Task Subtract_LocalDateTime()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusDays(value.Id) - value.DateTime == Period.FromDays(value.Id)),
            "to_days(");
    }

    [Fact]
    public async Task Year()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.DateTime.Year == 2024), "year(");
    }

    [Fact]
    public async Task Month()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.DateTime.Month == 1), "month(");
    }

    [Fact]
    public async Task Day()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.DateTime.Day == 2), "day(");
    }

    [Fact]
    public async Task DayOfYear()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.DateTime.DayOfYear == 2), "dayofyear(");
    }

    [Fact]
    public async Task Hour()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.DateTime.Hour == 12), "hour(");
    }

    [Fact]
    public async Task Minute()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.DateTime.Minute == 30), "minute(");
    }

    [Fact]
    public async Task Second()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.DateTime.Second == 45), "second(");
    }

    [Fact]
    public async Task Date()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.Date == new LocalDate(2024, 1, 2)),
            "CAST(");
    }

    [Fact]
    public async Task TimeOfDay()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.TimeOfDay == new LocalTime(12, 30, 45)),
            "CAST(");
    }

    [Fact]
    public async Task PlusDays()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusDays(1) == new LocalDateTime(2024, 1, 3, 12, 30, 45)),
            "to_days(");
    }

    [Fact]
    public async Task PlusYears()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusYears(1) == new LocalDateTime(2025, 1, 2, 12, 30, 45)),
            "to_years(");
    }

    [Fact]
    public async Task PlusMonths()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusMonths(1) == new LocalDateTime(2024, 2, 2, 12, 30, 45)),
            "to_months(");
    }

    [Fact]
    public async Task PlusWeeks()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusWeeks(1) == new LocalDateTime(2024, 1, 9, 12, 30, 45)),
            "to_weeks(");
    }

    [Fact]
    public async Task PlusHours()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusHours(1) == new LocalDateTime(2024, 1, 2, 13, 30, 45)),
            "to_hours(");
    }

    [Fact]
    public async Task PlusMinutes()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusMinutes(1) == new LocalDateTime(2024, 1, 2, 12, 31, 45)),
            "to_minutes(");
    }

    [Fact]
    public async Task PlusSeconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusSeconds(1) == new LocalDateTime(2024, 1, 2, 12, 30, 46)),
            "to_seconds(");
    }

    [Fact]
    public async Task PlusMilliseconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.PlusMilliseconds(1) == new LocalDateTime(2024, 1, 2, 12, 30, 45, 1)),
            "to_milliseconds(");
    }

    [Fact]
    public async Task MinusHours()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.Minus(Period.FromHours(value.Id)) == new LocalDateTime(2024, 1, 2, 11, 30, 45)),
            "to_hours(");
    }

    [Fact]
    public async Task PlusPeriod()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.DateTime.Plus(Period.FromMinutes(value.Id * 30))
                == new LocalDateTime(2024, 1, 2, 13, 0, 45)),
            "to_minutes(");
    }
}
