using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Translations;

public class JsonTranslationsDuckDBTest : JsonTranslationsRelationalTestBase<JsonTranslationsDuckDBTest.JsonTranslationsQueryDuckDBFixture>
{
    public JsonTranslationsDuckDBTest(JsonTranslationsQueryDuckDBFixture fixture)
        : base(fixture)
    {
    }

    public class JsonTranslationsQueryDuckDBFixture : JsonTranslationsQueryFixtureBase, ITestSqlLoggerFactory
    {
        protected override ITestStoreFactory TestStoreFactory
            => DuckDBTestStoreFactory.Instance;

        protected override string RemoveJsonProperty(string column, string property)
            => $"json_remove({column}, '$.{property}')";
    }
}
