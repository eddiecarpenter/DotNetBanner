using Banner;

namespace Banner.Tests;

/// <summary>
/// The colour decision behind <c>Banner()</c>, <c>PrintBanner()</c>, <c>AddBanner()</c> and <c>BannerAutoPrint</c>:
/// NO_COLOR first, then forcing (BannerForceColor or FORCE_COLOR), then the console.
/// </summary>
public class ColorDecisionTest
{
    private static bool Decide(
        string? noColor = null,
        string? forceColor = null,
        bool forceColorProperty = false,
        bool redirected = false,
        string? term = "xterm-256color")
        => BannerRuntime.ShouldUseColor(noColor, forceColor, forceColorProperty, redirected, term);

    [Fact]
    public void AnInteractiveTerminal_GetsColour()
        => Assert.True(Decide());

    [Fact]
    public void RedirectedOutput_IsPlain()
        => Assert.False(Decide(redirected: true));

    [Fact]
    public void ADumbTerminal_IsPlain()
        => Assert.False(Decide(term: "dumb"));

    [Fact]
    public void NoColor_IsPlain()
        => Assert.False(Decide(noColor: "1"));

    [Fact]
    public void AnEmptyNoColor_IsIgnored()
        => Assert.True(Decide(noColor: ""));

    [Theory]
    [InlineData("1")]
    [InlineData("true")]
    [InlineData("3")]
    [InlineData("yes")]
    public void ForceColor_GivesColourWhenRedirected(string value)
        => Assert.True(Decide(forceColor: value, redirected: true));

    [Fact]
    public void ForceColor_GivesColourOnADumbTerminal()
        => Assert.True(Decide(forceColor: "1", redirected: true, term: "dumb"));

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("false")]
    [InlineData("FALSE")]
    public void ForceColorOffOrEmpty_DoesNotForce(string value)
        => Assert.False(Decide(forceColor: value, redirected: true));

    [Theory]
    [InlineData("0")]
    [InlineData("false")]
    public void ForceColorOff_DoesNotDisableColour(string value)
        => Assert.True(Decide(forceColor: value));

    [Fact]
    public void TheBannerForceColorProperty_GivesColourWhenRedirected()
        => Assert.True(Decide(forceColorProperty: true, redirected: true, term: "dumb"));

    [Fact]
    public void NoColor_BeatsForceColor()
        => Assert.False(Decide(noColor: "1", forceColor: "1"));

    [Fact]
    public void NoColor_BeatsTheBannerForceColorProperty()
        => Assert.False(Decide(noColor: "1", forceColorProperty: true));
}
