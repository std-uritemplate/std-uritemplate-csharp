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
}
