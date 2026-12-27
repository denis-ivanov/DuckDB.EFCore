using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public class OffsetTimeTranslationsTest : QueryTestBase<NodaTimeTranslationFixture>
{
    public OffsetTimeTranslationsTest(NodaTimeTranslationFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact]
    public async Task Hour()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.OffsetTime.Hour == 13), "hour(");
    }

    [Fact]
    public async Task Minute()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.OffsetTime.Minute == 40), "minute(");
    }

    [Fact]
    public async Task Second()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(context.Values.Where(value => value.OffsetTime.Second == 0), "second(");
    }

}