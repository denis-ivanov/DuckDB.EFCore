using Xunit;

namespace Microsoft.EntityFrameworkCore;

public class SerializationDuckDBTest : SerializationTestBase<F1DuckDBFixture>
{
    public SerializationDuckDBTest(F1DuckDBFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture)
    {
        Fixture.TestSqlLoggerFactory.Clear();
        Fixture.TestSqlLoggerFactory.SetTestOutputHelper(testOutputHelper);
    }
}
