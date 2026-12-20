using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Sevk.Markup;

internal static class TagScanner
{
    private static readonly Regex DivOpen = OpeningPattern("div");
    private static readonly Regex DivClose = ClosingPattern("div");
    private static readonly Regex HiddenStyle = new(@"style=[""'][^""']*display:\s*none", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex CodeBlockOpen = OpeningPattern("codeblock");
    private static readonly Regex CodeBlockClose = ClosingPattern("codeblock");
    private static readonly Regex HeldMark = new("\u007F(?:\u007F|([0-9]+)\u007F)", RegexOptions.Compiled);

    public static string HoldCodeBlocks(string text, List<HeldCodeBlock> held)
    {
        var output = new StringBuilder();
        var lastIndex = 0;

        while (true)
        {
            var opening = CodeBlockOpen.Match(text, lastIndex);
            if (!opening.Success)
            {
                break;
            }
            var open = opening.Index;
            var closingBracket = FindTagEnd(text, open + 10);
            if (closingBracket == -1)
            {
                break;
            }
            var closing = CodeBlockClose.Match(text, closingBracket + 1);
            if (!closing.Success)
            {
                break;
            }
            var end = closing.Index + closing.Length;

            output.Append(text.Substring(lastIndex, open - lastIndex).Replace("\u007F", "\u007F\u007F"));
            output.Append('\u007F').Append(held.Count).Append('\u007F');
            held.Add(new HeldCodeBlock(
                text.Substring(open, end - open),
                text.Substring(open + 10, closingBracket - open - 10),
                text.Substring(closingBracket + 1, closing.Index - closingBracket - 1)));
            lastIndex = end;
        }

        return output.Append(text.Substring(lastIndex).Replace("\u007F", "\u007F\u007F")).ToString();
    }

    public static string ReleaseCodeBlocks(string text, List<HeldCodeBlock> held, Func<HeldCodeBlock, int, string> render)
    {
        var output = new StringBuilder();
        var lastIndex = 0;

        foreach (Match mark in HeldMark.Matches(text))
        {
            output.Append(text, lastIndex, mark.Index - lastIndex);
            lastIndex = mark.Index + mark.Length;

            if (!mark.Groups[1].Success)
            {
                output.Append('\u007F');
                continue;
            }

            var known = int.TryParse(mark.Groups[1].ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var index) && index < held.Count;
            output.Append(known ? render(held[index], output.Length) : mark.Value);
        }

        return output.Append(text, lastIndex, text.Length - lastIndex).ToString();
    }

    public static string WrittenCodeBlocks(string text, List<HeldCodeBlock> held)
    {
        return ReleaseCodeBlocks(text, held, (block, _) => block.Source);
    }

    public static string ReplaceSelfClosing(string source, string tag, bool selfCloseOnly, Func<string, string> processor)
    {
        var opening = OpeningPattern(tag);
        var nameLength = tag.Length + 1;
        var output = new StringBuilder();
        var lastIndex = 0;
        var position = 0;

        while (position <= source.Length)
        {
            var match = opening.Match(source, position);
            if (!match.Success)
            {
                break;
            }
            var open = match.Index;
            var closingBracket = FindTagEnd(source, open + nameLength);
            if (closingBracket == -1)
            {
                break;
            }
            position = closingBracket + 1;
            if (selfCloseOnly && source[closingBracket - 1] != '/')
            {
                continue;
            }

            var attributesEnd = selfCloseOnly ? closingBracket - 1 : closingBracket;
            output.Append(source, lastIndex, open - lastIndex);
            output.Append(processor(source.Substring(open + nameLength, attributesEnd - open - nameLength)));
            lastIndex = closingBracket + 1;
        }

        return output.Append(source, lastIndex, source.Length - lastIndex).ToString();
    }

    public static string? GetFirstTagContent(string source, string tag)
    {
        var opening = OpeningPattern(tag).Match(source);
        if (!opening.Success)
        {
            return null;
        }
        var closingBracket = FindTagEnd(source, opening.Index + tag.Length + 1);
        if (closingBracket == -1)
        {
            return null;
        }
        var closing = ClosingPattern(tag).Match(source, closingBracket + 1);
        if (!closing.Success)
        {
            return null;
        }
        return source.Substring(closingBracket + 1, closing.Index - closingBracket - 1);
    }

    public static List<string> GetAllTagContents(string source, string tag)
    {
        var opening = OpeningPattern(tag);
        var closing = ClosingPattern(tag);
        var contents = new List<string>();
        var position = 0;

        while (position <= source.Length)
        {
            var match = opening.Match(source, position);
            if (!match.Success)
            {
                break;
            }
            var closingBracket = FindTagEnd(source, match.Index + tag.Length + 1);
            if (closingBracket == -1)
            {
                break;
            }
            var close = closing.Match(source, closingBracket + 1);
            if (!close.Success)
            {
                break;
            }
            contents.Add(source.Substring(closingBracket + 1, close.Index - closingBracket - 1));
            position = close.Index + close.Length;
        }

        return contents;
    }

    public static string StripTagPairs(string source, string tag)
    {
        var opening = OpeningPattern(tag);
        var closing = ClosingPattern(tag);
        var output = new StringBuilder();
        var lastIndex = 0;
        var position = 0;

        while (position <= source.Length)
        {
            var match = opening.Match(source, position);
            if (!match.Success)
            {
                break;
            }
            var closingBracket = FindTagEnd(source, match.Index + tag.Length + 1);
            if (closingBracket == -1)
            {
                break;
            }
            var close = closing.Match(source, closingBracket + 1);
            if (!close.Success)
            {
                break;
            }
            output.Append(source, lastIndex, match.Index - lastIndex);
            lastIndex = close.Index + close.Length;
            position = lastIndex;
        }

        return output.Append(source, lastIndex, source.Length - lastIndex).ToString();
    }

    public static List<string> GetTagAttributes(string source, string tag)
    {
        var opening = OpeningPattern(tag);
        var attributes = new List<string>();
        var position = 0;

        while (position <= source.Length)
        {
            var match = opening.Match(source, position);
            if (!match.Success)
            {
                break;
            }
            var closingBracket = FindTagEnd(source, match.Index + tag.Length + 1);
            if (closingBracket == -1)
            {
                break;
            }
            attributes.Add(source.Substring(match.Index + tag.Length + 1, closingBracket - match.Index - tag.Length - 1));
            position = closingBracket + 1;
        }

        return attributes;
    }

    public static (string Inner, string Full)? FindHiddenPreviewDiv(string html)
    {
        var position = 0;

        while (position <= html.Length)
        {
            var opening = DivOpen.Match(html, position);
            if (!opening.Success)
            {
                return null;
            }
            var open = opening.Index;
            var closingBracket = FindTagEnd(html, open + 4);
            if (closingBracket == -1)
            {
                return null;
            }
            if (HiddenStyle.IsMatch(html.Substring(open, closingBracket - open + 1)))
            {
                var closing = DivClose.Match(html, closingBracket + 1);
                if (!closing.Success)
                {
                    return null;
                }
                return (html.Substring(closingBracket + 1, closing.Index - closingBracket - 1), html.Substring(open, closing.Index + closing.Length - open));
            }
            position = closingBracket + 1;
        }

        return null;
    }

    public static int FindTagEnd(string source, int from)
    {
        var quote = '\0';

        for (var index = from; index < source.Length; index++)
        {
            var current = source[index];

            if (quote != '\0')
            {
                if (current == '<')
                {
                    break;
                }
                if (current == quote)
                {
                    quote = '\0';
                }
            }
            else if ((current == '"' || current == '\'') && source[index - 1] == '=')
            {
                quote = current;
            }
            else if (current == '>')
            {
                return index;
            }
        }

        return source.IndexOf('>', from);
    }

    public static Regex OpeningPattern(string tag)
    {
        return new Regex("<" + AsciiName(tag) + @"(?=[ \t\n\r\f/>])");
    }

    public static Regex ClosingPattern(string tag)
    {
        return new Regex("</" + AsciiName(tag) + ">");
    }

    private static string AsciiName(string tag)
    {
        return string.Concat(tag.Select(letter => letter is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z')
            ? $"[{char.ToLowerInvariant(letter)}{char.ToUpperInvariant(letter)}]"
            : Regex.Escape(letter.ToString())));
    }
}
