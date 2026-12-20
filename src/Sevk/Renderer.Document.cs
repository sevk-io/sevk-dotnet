using System.Linq;
using System.Text.RegularExpressions;

namespace Sevk.Markup;

public static partial class Renderer
{
    private static readonly Regex LinkWithHref = new(@"<[lL][iI][nN][kK]([ \t\n\r\f]+(?:[\w-]+=(?:""[^""]*""|'[^']*')\s+)*)[hH][rR][eE][fF]=", RegexOptions.Compiled);

    private static string NormalizeMarkup(string content)
    {
        var result = content;

        result = LinkWithHref.Replace(result, "<sevk-link${1}href=");
        result = TagScanner.ClosingPattern("link").Replace(result, "</sevk-link>");

        if (!result.Contains("<sevk-email") && !result.Contains("<email") && !result.Contains("<mail"))
        {
            result = $"<mail><body>{result}</body></mail>";
        }

        return result;
    }

    private static string GenerateFontLinks(List<FontConfig> fonts)
    {
        var links = new List<string>();

        foreach (var font in fonts)
        {
            links.Add($"<link href=\"{font.Url}\" rel=\"stylesheet\" type=\"text/css\" />");
        }

        return string.Join("\n", links);
    }

    /// <summary>Splits markup into its body and head settings.</summary>
    public static ParsedEmailContent ParseEmailHtml(string content)
    {
        var held = new List<HeldCodeBlock>();
        var text = TagScanner.HoldCodeBlocks(content, held);
        var parsed = TagScanner.OpeningPattern("email").IsMatch(text) || TagScanner.OpeningPattern("mail").IsMatch(text)
            ? ParseSevkMarkup(text)
            : ParseHtmlDocument(text);
        var headSettings = parsed.HeadSettings;

        parsed.Body = TagScanner.WrittenCodeBlocks(parsed.Body, held);
        headSettings.Title = TagScanner.WrittenCodeBlocks(headSettings.Title, held);
        headSettings.PreviewText = TagScanner.WrittenCodeBlocks(headSettings.PreviewText, held);
        headSettings.Styles = TagScanner.WrittenCodeBlocks(headSettings.Styles, held);
        headSettings.Lang = TagScanner.WrittenCodeBlocks(headSettings.Lang, held);
        headSettings.Dir = TagScanner.WrittenCodeBlocks(headSettings.Dir, held);

        foreach (var font in headSettings.Fonts)
        {
            font.Name = TagScanner.WrittenCodeBlocks(font.Name, held);
            font.Url = TagScanner.WrittenCodeBlocks(font.Url, held);
        }

        return parsed;
    }

    private static void ReadRootLanguage(List<string> rootAttributes, EmailHeadSettings headSettings)
    {
        if (rootAttributes.Count == 0)
        {
            return;
        }

        var langMatch = Regex.Match(rootAttributes[0], @"(^|[ \t\n\r\f])lang=[""']([^""']*)[""']", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var dirMatch = Regex.Match(rootAttributes[0], @"(^|[ \t\n\r\f])dir=[""']([^""']*)[""']", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        if (langMatch.Success)
        {
            headSettings.Lang = langMatch.Groups[2].Value;
        }
        if (dirMatch.Success)
        {
            headSettings.Dir = dirMatch.Groups[2].Value;
        }
    }

    private static ParsedEmailContent ParseHtmlDocument(string content)
    {
        var headSettings = new EmailHeadSettings
        {
            Title = (TagScanner.GetFirstTagContent(content, "title") ?? "").Trim(),
            Styles = string.Join("\n", TagScanner.GetAllTagContents(content, "style")),
        };
        ReadRootLanguage(TagScanner.GetTagAttributes(content, "html"), headSettings);

        foreach (var attributes in TagScanner.GetTagAttributes(content, "link"))
        {
            var hrefMatch = Regex.Match(attributes, @"href=[""']([^""']*)[""']", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (!hrefMatch.Success || !hrefMatch.Groups[1].Value.ToLowerInvariant().Contains("fonts"))
            {
                continue;
            }

            var url = hrefMatch.Groups[1].Value;
            var index = headSettings.Fonts.Count;
            var familyMatch = Regex.Match(url, @"family=([^:&]+)");
            headSettings.Fonts.Add(new FontConfig
            {
                Id = $"font-{index}",
                Name = familyMatch.Success ? familyMatch.Groups[1].Value.Replace("+", " ") : $"Font {index + 1}",
                Url = url
            });
        }

        var preview = TagScanner.FindHiddenPreviewDiv(content);
        var body = TagScanner.GetFirstTagContent(content, "body") ?? content;

        if (preview is { } hidden)
        {
            headSettings.PreviewText = hidden.Inner.Trim();
            body = ReplaceFirst(body, hidden.Full);
        }

        return new ParsedEmailContent { Body = body.Trim(), HeadSettings = headSettings };
    }

    private static ParsedEmailContent ParseSevkMarkup(string content)
    {
        var headSettings = new EmailHeadSettings();

        var rootAttributes = TagScanner.GetTagAttributes(content, "email");
        if (rootAttributes.Count == 0)
        {
            rootAttributes = TagScanner.GetTagAttributes(content, "mail");
        }
        ReadRootLanguage(rootAttributes, headSettings);

        headSettings.Title = (TagScanner.GetFirstTagContent(content, "title") ?? "").Trim();
        headSettings.PreviewText = (TagScanner.GetFirstTagContent(content, "preview") ?? "").Trim();
        headSettings.Styles = string.Join("\n", TagScanner.GetAllTagContents(content, "style")
            .Select(style => style.Trim())
            .Where(style => style.Length > 0));

        var seenFontUrls = new HashSet<string>();

        foreach (var attributes in TagScanner.GetTagAttributes(content, "font"))
        {
            var nameMatch = Regex.Match(attributes, @"name=[""']([^""']*)[""']", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            var urlMatch = Regex.Match(attributes, @"url=[""']([^""']*)[""']", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (!nameMatch.Success || !urlMatch.Success || !seenFontUrls.Add(urlMatch.Groups[1].Value))
            {
                continue;
            }

            headSettings.Fonts.Add(new FontConfig
            {
                Id = $"font-{headSettings.Fonts.Count}",
                Name = nameMatch.Groups[1].Value,
                Url = urlMatch.Groups[1].Value
            });
        }

        var body = (TagScanner.GetFirstTagContent(content, "body") ?? "").Trim();

        if (body.Length == 0)
        {
            var stripped = TagScanner.ReplaceSelfClosing(content, "email", false, _ => "");
            stripped = Regex.Replace(TagScanner.ReplaceSelfClosing(stripped, "mail", false, _ => ""), @"</(?:email|mail)>", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            foreach (var tag in new[] { "head", "title", "preview", "style" })
            {
                stripped = TagScanner.StripTagPairs(stripped, tag);
            }
            body = Regex.Replace(TagScanner.ReplaceSelfClosing(stripped, "font", false, _ => ""), @"</font>", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant).Trim();
        }

        return new ParsedEmailContent { Body = body, HeadSettings = headSettings };
    }

    private static string ReplaceFirst(string value, string needle)
    {
        var index = value.IndexOf(needle, StringComparison.Ordinal);

        return index < 0 ? value : value.Remove(index, needle.Length);
    }
}
