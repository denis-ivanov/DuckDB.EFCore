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

    [Fact]
    public async Task Hour()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Time.Hour == 12), "hour(");
    }

    [Fact]
    public async Task Minute()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Time.Minute == 30), "minute(");
    }

    [Fact]
    public async Task Second()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.Time.Second == 45), "second(");
    }

    [Fact]
    public async Task PlusHours()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Time.PlusHours(1) == new LocalTime(13, 30, 45)),
            "to_hours(");
    }

    [Fact]
    public async Task PlusMinutes()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Time.PlusMinutes(1) == new LocalTime(12, 31, 45)),
            "to_minutes(");
    }

    [Fact]
    public async Task PlusSeconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Time.PlusSeconds(1) == new LocalTime(12, 30, 46)),
            "to_seconds(");
    }

    [Fact]
    public async Task PlusMilliseconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Time.PlusMilliseconds(1) == new LocalTime(12, 30, 45, 1)),
            "to_milliseconds(");
    }

    [Fact]
    public async Task MinusMinutes()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Time.Minus(Period.FromMinutes(value.Id * 30)) == new LocalTime(12, 0, 45)),
            "to_minutes(");
    }

    [Fact]
    public async Task PlusPeriod()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Time.Plus(Period.FromSeconds(value.Id * 15)) == new LocalTime(12, 31, 0)),
            "to_seconds(");
    }
}