using Ardalis.GuardClauses;
using Xunit;

namespace GuardClauses.UnitTests;

public class GuardAgainstNullReturnsInput
{
    [Fact]
    public void ReturnsSameReferenceGivenNonNullObject()
    {
        var input = new object();

        var result = Guard.Against.Null(input, nameof(input));

        Assert.Same(input, result);
    }
}
