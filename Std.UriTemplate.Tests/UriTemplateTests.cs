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
    public void FloatsExpandNegativeZeroAsZero()
    {
        var substitutions = new Dictionary<string, object>
        {
            ["f"] = 0.1f,
            ["g"] = 1f,
            ["z"] = -0f,
            ["d"] = -0d,
        };
        Assert.Equal("0.1,1,0,0", Std.UriTemplate.Expand("{f,g,z,d}", substitutions));
    }
}
