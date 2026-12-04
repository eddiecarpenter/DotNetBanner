using System.Globalization;
using System.Text;

namespace Banner.Generator;

/// <summary>
/// Decodes the escaped copies of <c>BannerText</c> and <c>BannerColor</c> that
/// <c>buildTransitive/DotNetBanner.targets</c> hands to the generator.
/// <para>
/// A compiler-visible property reaches the generator through the <c>.editorconfig</c> file MSBuild
/// generates, which Roslyn reads by <c>.editorconfig</c> rules: <c>#</c> and <c>;</c> start a
/// comment, even mid-value. The targets file escapes <c>\</c>, <c>#</c> and <c>;</c> as <c>\\</c>,
/// <c>\x23</c> and <c>\x3b</c>; this is the exact inverse, so the generator sees the value as
/// written (including a <c>\n</c> line break, which stays two characters for the renderer).
/// </para>
/// </summary>
internal static class BannerSettingEncoding
{
    /// <summary>Undoes the escaping: <c>\\</c> becomes <c>\</c>, <c>\xHH</c> the character HH.
    /// Anything else, a lone <c>\</c> included, is kept as it is.</summary>
    internal static string Decode(string escaped)
    {
        if (escaped.IndexOf('\\') < 0)
        {
            return escaped;
        }

        var sb = new StringBuilder(escaped.Length);
        for (var i = 0; i < escaped.Length; i++)
        {
            var c = escaped[i];
            if (c == '\\' && i + 1 < escaped.Length && escaped[i + 1] == '\\')
            {
                sb.Append('\\');
                i++;
            }
            else if (c == '\\' && i + 3 < escaped.Length && escaped[i + 1] == 'x'
                     && int.TryParse(escaped.Substring(i + 2, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var code))
            {
                sb.Append((char)code);
                i += 3;
            }
            else
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }
}
