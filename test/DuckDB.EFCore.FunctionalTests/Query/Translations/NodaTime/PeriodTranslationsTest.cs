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

    [Fact]
    public async Task Years()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Period.Years == 0), "year(");
    }

    [Fact]
    public async Task Months()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Period.Months == 0), "month(");
    }

    [Fact]
    public async Task Weeks_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        NodaTimeTranslationTestHelpers.AssertTranslationFailed(context.Values.Where(value => value.Period.Weeks == 0));
    }

    [Fact]
    public async Task Days()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Period.Days == 3), "day(");
    }

    [Fact]
    public async Task Hours()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Period.Hours == 4), "hour(");
    }

    [Fact]
    public async Task Minutes()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Period.Minutes == 0), "minute(");
    }

    [Fact]
    public async Task Seconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Period.Seconds == 5), "second(");
    }

    [Fact]
    public async Task FromYears()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromYears(value.Id).Years == 1),
            "to_years(");
    }

    [Fact]
    public async Task FromMonths()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromMonths(value.Id).Months == 1),
            "to_months(");
    }

    [Fact]
    public async Task FromWeeks()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromWeeks(value.Id).Days == 7),
            "to_weeks(");
    }

    [Fact]
    public async Task FromDays()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromDays(value.Id).Days == 1),
            "to_days(");
    }

    [Fact]
    public async Task FromHours()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromHours(value.Id).Hours == 1),
            "to_hours(");
    }

    [Fact]
    public async Task FromMinutes()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromMinutes(value.Id).Minutes == 1),
            "to_minutes(");
    }

    [Fact]
    public async Task FromSeconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromSeconds(value.Id).Seconds == 1),
            "to_seconds(");
    }

    [Fact]
    public async Task FromMilliseconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Period.FromMilliseconds(value.Id).Seconds == 0),
            "to_milliseconds(");
    }

    [Fact]
    public async Task Milliseconds_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        NodaTimeTranslationTestHelpers.AssertTranslationFailed(context.Values.Where(value => value.Period.Milliseconds == 0));
    }

    [Fact]
    public async Task Nanoseconds_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        NodaTimeTranslationTestHelpers.AssertTranslationFailed(context.Values.Where(value => value.Period.Nanoseconds == 0));
    }

    [Fact]
    public async Task Ticks_are_not_translated()
    {
        await using var context = Fixture.CreateContext();
        NodaTimeTranslationTestHelpers.AssertTranslationFailed(context.Values.Where(value => value.Period.Ticks == 0));
    }
}
