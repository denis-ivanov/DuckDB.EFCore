using Xunit;

namespace Microsoft.EntityFrameworkCore.Query.Associations.ComplexJson;

public class ComplexJsonBulkUpdateDuckDBTest : ComplexJsonBulkUpdateRelationalTestBase<ComplexJsonDuckDBFixture>
{
    public ComplexJsonBulkUpdateDuckDBTest(ComplexJsonDuckDBFixture fixture, ITestOutputHelper testOutputHelper)
        : base(fixture, testOutputHelper)
    {
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_inside_primitive_collection()
    {
        return base.Update_inside_primitive_collection();
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_nested_associate_to_inline_with_lambda()
    {
        return base.Update_nested_associate_to_inline_with_lambda();
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_nested_associate_to_parameter()
    {
        return base.Update_nested_associate_to_parameter();
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_nested_collection_to_inline_with_lambda()
    {
        return base.Update_nested_collection_to_inline_with_lambda();
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_nested_collection_to_parameter()
    {
        return base.Update_nested_collection_to_parameter();
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_primitive_collection_to_another_collection()
    {
        return base.Update_primitive_collection_to_another_collection();
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_primitive_collection_to_constant()
    {
        return base.Update_primitive_collection_to_constant();
    }

    [Fact(Skip = DuckDBSkipReasons.Tbd)]
    public override Task Update_primitive_collection_to_parameter()
    {
        return base.Update_primitive_collection_to_parameter();
    }
}
