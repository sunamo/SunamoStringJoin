namespace SunamoStringJoin.Tests;

/// <summary>
/// Tests of JoinNL.
/// </summary>
public class SHJoinLineTests
{
    /// <summary>
    /// JoinNL uses the platform line break and can drop the trailing one.
    /// </summary>
    [Fact]
    public void JoinNLUsesEnvironmentNewLine()
    {
        Assert.Equal("a" + Environment.NewLine + "b", SHJoin.JoinNL(new List<string> { "a", "b" }));
        Assert.Equal("a", SHJoin.JoinNL(new List<string> { "a", "" }, true));
    }
}
