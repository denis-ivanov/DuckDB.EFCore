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

    [Fact]
    public async Task Year()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Date.Year == 2024), "year(");
    }

    [Fact]
    public async Task Month()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Date.Month == 1), "month(");
    }

    [Fact]
    public async Task Day()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Date.Day == 2), "day(");
    }

    [Fact]
    public async Task DayOfYear()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Date.DayOfYear == 2), "dayofyear(");
    }

    [Fact]
    public async Task DayOfWeek()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Date.DayOfWeek == IsoDayOfWeek.Tuesday),
            "dayofweek(");
    }

    [Fact]
    public async Task PlusDays()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Date.PlusDays(1) == new LocalDate(2024, 1, 3)),
            "to_days(");
    }

    [Fact]
    public async Task PlusYears()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Date.PlusYears(1) == new LocalDate(2025, 1, 2)),
            "to_years(");
    }

    [Fact]
    public async Task PlusMonths()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Date.PlusMonths(1) == new LocalDate(2024, 2, 2)),
            "to_months(");
    }

    [Fact]
    public async Task MinusMonths()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Date.Minus(Period.FromMonths(value.Id)) == new LocalDate(2023, 12, 2)),
            "to_months(");
    }

    [Fact]
    public async Task PlusWeeks()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Date.PlusWeeks(1) == new LocalDate(2024, 1, 9)),
            "to_weeks(");
    }

    [Fact]
    public async Task PlusPeriod()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Date.Plus(Period.FromMonths(value.Id)) == new LocalDate(2024, 2, 2)),
            "to_months(");
    }
}
