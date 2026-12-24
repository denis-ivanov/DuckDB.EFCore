using Microsoft.EntityFrameworkCore.TestUtilities;
using Xunit;

namespace Microsoft.EntityFrameworkCore.Query;

public class AdHocPrecompiledQueryDuckDBTest : AdHocPrecompiledQueryRelationalTestBase
{
    public AdHocPrecompiledQueryDuckDBTest(NonSharedFixture fixture, ITestOutputHelper testOutputHelper) : base(fixture, testOutputHelper)
    {
    }

    protected override bool AlwaysPrintGeneratedSources
        => false;

    protected override ITestStoreFactory NonSharedTestStoreFactory
        => DuckDBTestStoreFactory.Instance;

    protected override PrecompiledQueryTestHelpers PrecompiledQueryTestHelpers
        => DuckDBPrecompiledQueryTestHelpers.Instance;
}
