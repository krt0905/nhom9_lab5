namespace EmailClient.Services;

using System.Net;
using System.Text.RegularExpressions;
using MimeKit;

/// <summary>
/// Extracts displayable plain text from MIME messages (FR-04).
///
/// Security approach: email HTML is untrusted input. This client never renders
/// email HTML in a browser control - HTML bodies are converted to plain text,
/// which removes scripts, styles, iframes and tracking pixels by construction.
/// The trade-off (no rich formatting) is documented in the README.
/// </summary>
public static partial class EmailBodyFormatter
{
    [GeneratedRegex(@"<(script|style)\b[^>]*>.*?</\1\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled)]
    private static partial Regex ScriptOrStyleBlock();

    [GeneratedRegex(@"<br\s*/?>|</p\s*>|</div\s*>|</li\s*>|</tr\s*>|</h[1-6]\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex LineBreakTag();

    [GeneratedRegex(@"<[^>]*>", RegexOptions.Compiled)]
    private static partial Regex AnyTag();

    [GeneratedRegex(@"\n{3,}", RegexOptions.Compiled)]
    private static partial Regex ExtraBlankLines();

    /// <summary>Returns the best plain-text representation of the message body.</summary>
    public static string ToPlainText(MimeMessage message)
    {
        string? text = message.TextBody;
        if (!string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        string? html = message.HtmlBody;
        if (!string.IsNullOrWhiteSpace(html))
        {
            return HtmlToPlainText(html);
        }

        return "(This message has no readable text body.)";
    }

    /// <summary>Converts untrusted email HTML to plain text (no active content).</summary>
    public static string HtmlToPlainText(string html)
    {
        string text = ScriptOrStyleBlock().Replace(html, string.Empty);
        text = LineBreakTag().Replace(text, "\n");
        text = AnyTag().Replace(text, string.Empty);
        text = WebUtility.HtmlDecode(text);
        text = text.Replace("\r", string.Empty);
        return ExtraBlankLines().Replace(text.Trim(), "\n\n");
    }
}
