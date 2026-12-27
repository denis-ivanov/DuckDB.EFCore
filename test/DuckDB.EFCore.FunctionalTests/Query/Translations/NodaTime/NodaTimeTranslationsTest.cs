using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations.NodaTime;

internal static class NodaTimeTranslationTestHelpers
{
    public static async Task AssertTranslatedQuery(IQueryable<NodaTimeTranslationValue> query, string sqlFragment)
    {
        Assert.Contains(sqlFragment, query.ToQueryString(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(new[] { 1 }, await query.Select(value => value.Id).ToArrayAsync(TestContext.Current.CancellationToken));
    }

    public static void AssertTranslationFailed(IQueryable query)
        => Assert.Throws<InvalidOperationException>(() => query.ToQueryString());
}