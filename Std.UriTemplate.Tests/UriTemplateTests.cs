namespace Std.Tests;

public class UriTemplateTests
{
    [Fact]
    public void RfcExample()
    {
        var substitutions = new Dictionary<string, object>
        {
            ["x"] = "1024",
            ["y"] = "768",
        };
        Assert.Equal("?x=1024&y=768", Std.UriTemplate.Expand("{?x,y}", substitutions));
    }

    [Fact]
    public void FloatsUseTheShortestRoundTripDigitsInPlainNotation()
    {
        var substitutions = new Dictionary<string, object>
        {
            ["f"] = 0.1f,
            ["g"] = 1e21f,
        };
        Assert.Equal("0.1,1000000000000000000000", Std.UriTemplate.Expand("{f,g}", substitutions));
    }
}
