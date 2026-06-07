using Application.Abstraction.CQRS.Result;
using Shouldly;

namespace Application.Abstraction.Tests.CQRS.Result;

public class SuccessResultTests
{
    [Theory]
    [InlineData(SuccessResult.Done)]
    [InlineData(SuccessResult.Created)]
    [InlineData(SuccessResult.NoContent)]
    [InlineData(SuccessResult.Modified)]
    public void Enum_ShouldContainExpectedValue(SuccessResult value)
    {
        Enum.IsDefined(value).ShouldBeTrue();
    }

    [Fact]
    public void Enum_ShouldHaveExpectedMembers()
    {
        Enum.GetNames<SuccessResult>().ShouldBe(["Done", "Created", "NoContent", "Modified"]);
    }
}
