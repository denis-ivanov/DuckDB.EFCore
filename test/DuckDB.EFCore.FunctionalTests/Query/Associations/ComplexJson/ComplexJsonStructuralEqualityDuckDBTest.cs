using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;

public class ComplexJsonStructuralEqualityDuckDBTest: ComplexJsonStructuralEqualityRelationalTestBase<ComplexJsonDuckDBFixture>
{
    public ComplexJsonStructuralEqualityDuckDBTest(ComplexJsonDuckDBFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }
}
