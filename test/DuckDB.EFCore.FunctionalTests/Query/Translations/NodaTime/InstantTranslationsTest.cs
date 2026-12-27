using NodaTime;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

public class InstantTranslationsTest : QueryTestBase<NodaTimeTranslationFixture>
{
    public InstantTranslationsTest(NodaTimeTranslationFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }

    [Fact]
    public async Task ToUnixTimeSeconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Instant.ToUnixTimeSeconds() == 1_704_198_645),
            "epoch(");
    }

    [Fact]
    public async Task ToUnixTimeMilliseconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => value.Instant.ToUnixTimeMilliseconds() == 1_704_198_645_000),
            "epoch(");
    }

    [Fact]
    public async Task FromUnixTimeSeconds()
    {
        await using var context = Fixture.CreateContext();
        await NodaTimeTranslationTestHelpers.AssertTranslatedQuery(
            context.Values.Where(value => Instant.FromUnixTimeSeconds(value.Id) == Instant.FromUnixTimeSeconds(1)),
            "to_timestamp(");
    }

}