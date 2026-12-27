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

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task ToUnixTimeSeconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Instant.ToUnixTimeSeconds() == 1_704_198_645)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE CAST(floor(epoch(n."Instant")) AS BIGINT) = 1704198645
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task ToUnixTimeMilliseconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.Instant.ToUnixTimeMilliseconds() == 1_704_198_645_000)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE CAST(floor(epoch(n."Instant") * 1000.0) AS BIGINT) = 1704198645000
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task FromUnixTimeSeconds(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => Instant.FromUnixTimeSeconds(value.Id) == Instant.FromUnixTimeSeconds(1))
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE to_timestamp(CAST(CAST(n."Id" AS BIGINT) AS DOUBLE)) = TIMESTAMPTZ '1970-01-01 00:00:01+00'
            """);
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
}
