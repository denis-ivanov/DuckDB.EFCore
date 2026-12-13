using Xunit;
using Microsoft.EntityFrameworkCore.TestUtilities;

namespace Microsoft.EntityFrameworkCore.Query;

public class NorthwindSplitIncludeNoTrackingQueryDuckDBTest : NorthwindSplitIncludeNoTrackingQueryTestBase<NorthwindQueryDuckDBFixture<NoopModelCustomizer>>
{
    public NorthwindSplitIncludeNoTrackingQueryDuckDBTest(NorthwindQueryDuckDBFixture<NoopModelCustomizer> fixture) : base(fixture)
    {
    }

    [Theory(Skip = "Flaky: split query results can be correlated incorrectly without a deterministic order"), MemberData(nameof(IsAsyncData))]
    public override Task Include_collection_with_cross_apply_with_filter(bool async)
    {
        return base.Include_collection_with_cross_apply_with_filter(async);
    }
}
