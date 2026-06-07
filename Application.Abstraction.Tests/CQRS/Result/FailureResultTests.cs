using Application.Abstraction.CQRS.Result;
using Shouldly;

namespace Application.Abstraction.Tests.CQRS.Result;

public class FailureResultTests
{
    [Theory]
    [InlineData(FailureResult.Validation)]
    [InlineData(FailureResult.NotFound)]
    [InlineData(FailureResult.Unauthorized)]
    [InlineData(FailureResult.Forbidden)]
    [InlineData(FailureResult.Server)]
    [InlineData(FailureResult.Timeout)]
    public void Enum_ShouldContainExpectedValue(FailureResult value)
    {
        Enum.IsDefined(value).ShouldBeTrue();
    }

    [Fact]
    public void Enum_ShouldHaveExpectedMembers()
    {
        Enum.GetNames<FailureResult>().ShouldBe(
        [
            "Validation",
            "NotFound",
            "Unauthorized",
            "Forbidden",
            "Server",
            "Timeout"
        ]);
    }
}
