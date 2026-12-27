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

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Hour(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.OffsetTime.Hour == 13)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE hour(n."OffsetTime") = 13
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Minute(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.OffsetTime.Minute == 40)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE minute(n."OffsetTime") = 40
            """);
    }

    [Theory]
    [MemberData(nameof(IsAsyncData))]
    public async Task Second(bool async)
    {
        await AssertQuery(async, ss => ss.Set<NodaTimeTranslationValue>()
            .Where(value => value.OffsetTime.Second == 0)
            .Select(value => value.Id));

        AssertSql(
            """
            SELECT n."Id"
            FROM "NodaTimeTranslations" AS n
            WHERE second(n."OffsetTime") = 0
            """);
    }

    private void AssertSql(params string[] expected)
        => Fixture.TestSqlLoggerFactory.AssertBaseline(expected);
}
