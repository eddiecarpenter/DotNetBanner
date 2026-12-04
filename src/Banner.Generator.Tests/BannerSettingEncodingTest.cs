using JetBrains.Annotations;

namespace Banner.Generator.Tests;

[TestSubject(typeof(BannerSettingEncoding))]
public class BannerSettingEncodingTest
{
    // What buildTransitive/DotNetBanner.targets does: $(BannerText.Replace('\', '\\').Replace('#', '\x23').Replace(';', '\x3b'))
    private static string EscapeAsTheTargetsFileDoes(string value)
        => value.Replace("\\", "\\\\").Replace("#", "\\x23").Replace(";", "\\x3b");

    [Theory]
    [InlineData("{#ff8800}Dot{#33ccff}Net")] // the README's hex example: a '#' starts an .editorconfig comment
    [InlineData("#33ccff")]                  // a hex BannerColor
    [InlineData("Dot;Net")]                  // ';' starts one too
    [InlineData(@"Dot\nNet")]                // the renderer's line break stays two characters
    [InlineData(@"\x23 \\ \")]               // text that already looks escaped
    [InlineData("Banner")]                   // nothing to escape
    public void Decode_UndoesTheTargetsFileEscaping(string value)
    {
        var escaped = EscapeAsTheTargetsFileDoes(value);

        Assert.DoesNotContain("#", escaped, StringComparison.Ordinal);
        Assert.DoesNotContain(";", escaped, StringComparison.Ordinal);
        Assert.Equal(value, BannerSettingEncoding.Decode(escaped));
    }
}
