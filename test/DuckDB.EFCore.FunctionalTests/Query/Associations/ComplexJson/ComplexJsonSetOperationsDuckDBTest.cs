using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;

public class ComplexJsonSetOperationsDuckDBTest: ComplexJsonSetOperationsRelationalTestBase<ComplexJsonDuckDBFixture>
{
    public ComplexJsonSetOperationsDuckDBTest(ComplexJsonDuckDBFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
