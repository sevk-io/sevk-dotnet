using System.Text;
using System.Text.RegularExpressions;

namespace Sevk.Markup;

public static partial class Renderer
{
    private static (string Body, string GapStyles) ProcessMarkup(string content, List<HeldCodeBlock> held)
    {
        AssertMarkupDepth(content);
        var budget = new RenderBudget();
        var gapRules = new List<string>();

        var result = ProcessTag(content, "block", (attrs, inner) => ExpandBlock(attrs, inner, held), budget, true);
        result = TagScanner.ReplaceSelfClosing(result, "block", true, attributes => ExpandBlock(ParseAttributes(attributes, true), "", held));
        AssertMarkupDepth(result);
        result = LinkWithHref.Replace(result, "<sevk-link${1}href=");
        result = TagScanner.ClosingPattern("link").Replace(result, "</sevk-link>");

        string RenderSection(Dictionary<string, string> attrs, string inner)
        {
            var style = ExtractAllStyleAttributes(attrs);
            var tdStyle = new Dictionary<string, string>();

            foreach (var key in new[] { "padding", "padding-top", "padding-right", "padding-bottom", "padding-left" })
            {
                if (style.TryGetValue(key, out var pad))
                {
                    tdStyle[key] = pad;
                    style.Remove(key);
                }
            }
            if (style.TryGetValue("text-align", out var ta))
            {
                tdStyle["text-align"] = ta;
                style.Remove("text-align");
            }
            var radiusKeys = new[] { "border-radius", "border-top-left-radius", "border-top-right-radius", "border-bottom-left-radius", "border-bottom-right-radius" };
            foreach (var rk in radiusKeys)
            {
                if (style.ContainsKey(rk))
                {
                    style = new Dictionary<string, string>(style);
                    style["border-collapse"] = "separate";
                    break;
                }
            }

            return $@"<table align=""center"" width=""100%"" border=""0"" cellPadding=""0"" cellSpacing=""0"" role=""presentation"" style=""{StyleToString(style)}""{ClassAttribute(attrs)}>
<tbody>
<tr>
<td style=""{StyleToString(tdStyle)}"">{inner}</td>
</tr>
</tbody>
</table>";
        }
        result = ProcessTag(result, "section", RenderSection, budget);

        // columns are converted before rows so row layout can inspect the generated cells
        result = ProcessTag(result, "column", (attrs, inner) =>
        {
            var style = ExtractAllStyleAttributes(attrs);

            if (!style.ContainsKey("vertical-align"))
                style["vertical-align"] = "top";
            var styleStr = StyleToString(style);

            return $@"<td class=""{ClassList(attrs, "sevk-column")}"" style=""{styleStr}"">{inner}</td>";
        }, budget);

        var rowCounter = 0;
        result = ProcessTag(result, "row", (attrs, inner) =>
        {
            var gap = attrs.GetValueOrDefault("gap", "0");
            var style = ExtractAllStyleAttributes(attrs);
            style.Remove("gap");
            var styleStr = StyleToString(style);
            var gapPx = ReplaceFirst(gap, "px");
            var gapNum = ParsePx(gap);
            var rowId = $"sevk-row-{rowCounter++}";

            var processedInner = inner;
            var columnMatches = Regex.Matches(processedInner, @"class=""sevk-column[ ""]");
            var columnCount = columnMatches.Count;

            if (columnCount > 1)
            {
                var equalWidth = $"{Math.Floor(100.0 / columnCount)}%";
                processedInner = Regex.Replace(processedInner, @"<td class=""sevk-column((?: [^""]*)?)"" style=""([^""]*)""", (m) =>
                {
                    var existingStyle = m.Groups[2].Value;

                    if (OwnWidth.IsMatch(existingStyle))
                    {
                        return m.Value;
                    }

                    return $@"<td class=""sevk-column{m.Groups[1].Value}"" style=""width:{equalWidth};{existingStyle}""";
                });
            }

            if (gapNum > 0)
            {
                var spacerTd = $@"</td><td class=""sevk-gap"" style=""width:{gapPx}px;min-width:{gapPx}px"" width=""{gapPx}""></td><td class=""sevk-column";
                processedInner = Regex.Replace(processedInner, @"</td>\s*<td class=""sevk-column([ ""])", m => spacerTd + m.Groups[1].Value);
                gapRules.Add($".{rowId} .sevk-gap{{display:none !important;}}.{rowId} > tbody > tr > td.sevk-column{{display:block !important;width:100% !important;margin-bottom:{gapPx}px !important;}}.{rowId} > tbody > tr > td.sevk-column:last-of-type{{margin-bottom:0 !important;}}");
            }

            var claimedInner = Regex.Replace(processedInner, "class=\"sevk-column([ \"])", "class=\"sevk-column\u007F$1");

            return $@"<table align=""center"" width=""100%"" border=""0"" cellPadding=""0"" cellSpacing=""0"" role=""presentation"" class=""{ClassList(attrs, "sevk-row-table", rowId)}"" style=""{styleStr}"">
<tbody style=""width:100%"">
<tr style=""width:100%"">{claimedInner}</tr>
</tbody>
</table>";
        }, budget);
        result = Regex.Replace(result, "class=\"sevk-column\u007F([ \"])", "class=\"sevk-column$1");

        result = ProcessTag(result, "container", (attrs, inner) => ProcessContainer(attrs, inner), budget);

        result = ProcessTag(result, "heading", (attrs, inner) =>
        {
            var level = attrs.TryGetValue("level", out var requestedLevel) && requestedLevel.Length > 0 ? requestedLevel : "1";
            var style = ExtractAllStyleAttributes(attrs);

            if (!style.ContainsKey("margin"))
            {
                style["margin"] = "0";
            }

            var styleStr = StyleToString(style);

            return $@"<h{level} style=""{styleStr}""{ClassAttribute(attrs)}>{inner}</h{level}>";
        }, budget);

        result = ProcessTag(result, "paragraph", (attrs, inner) =>
        {
            var style = ExtractAllStyleAttributes(attrs);

            if (!style.ContainsKey("margin"))
            {
                style["margin"] = "0";
            }

            var styleStr = StyleToString(style);

            return $@"<p style=""{styleStr}""{ClassAttribute(attrs)}>{inner}</p>";
        }, budget);

        result = ProcessTag(result, "text", (attrs, inner) =>
        {
            var style = ExtractAllStyleAttributes(attrs);
            var styleStr = StyleToString(style);

            return $@"<span style=""{styleStr}""{ClassAttribute(attrs)}>{inner}</span>";
        }, budget);

        result = ProcessTag(result, "button", (attrs, inner) =>
        {
            return ProcessButton(attrs, ProcessImages(inner, false));
        }, budget);

        result = ProcessTag(result, "sevk-link", (attrs, inner) =>
        {
            var href = attrs.GetValueOrDefault("href", "");
            var target = attrs.GetValueOrDefault("target", "");
            href = href.Length > 0 ? href : "#";
            target = target.Length > 0 ? target : "_blank";
            var style = ExtractAllStyleAttributes(attrs);
            var styleStr = StyleToString(style);

            return $@"<a href=""{href}"" target=""{target}"" style=""{styleStr}""{ClassAttribute(attrs)}>{ProcessImages(inner, false)}</a>";
        }, budget);

        result = ProcessImagesOutsideAnchors(result);
        result = TagScanner.ReplaceSelfClosing(result, "divider", false, ProcessDivider);
        result = Regex.Replace(result, @"</divider>", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        result = Regex.Replace(result, @"</image>", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        result = ProcessTag(result, "list", (attrs, inner) =>
        {
            var listType = attrs.GetValueOrDefault("type", "unordered");
            var tag = listType == "ordered" ? "ol" : "ul";
            var style = ExtractAllStyleAttributes(attrs);

            if (!style.ContainsKey("margin"))
            {
                style["margin"] = "0";
            }
            if (attrs.TryGetValue("list-style-type", out var lst))
            {
                style["list-style-type"] = lst;
            }

            var styleStr = StyleToString(style);
            var classStr = ClassAttribute(attrs);
            return $@"<{tag} style=""{styleStr}""{classStr}>{inner}</{tag}>";
        }, budget);

        result = ProcessListItems(result, budget);

        budget.ChargeScanWork(result.Length);
        result = TagScanner.ReleaseCodeBlocks(result, held, (block, length) =>
        {
            var html = SyntaxHighlighter.ProcessCodeBlock(ParseAttributes(block.Attributes), block.Code, budget);
            if (length + html.Length > RenderBudget.MaxRenderOutput)
            {
                throw new ArgumentException($"Email markup expands beyond the maximum size of {RenderBudget.MaxRenderOutput} bytes");
            }
            return html;
        });

        var strayClosingTags = new[]
        {
            "container", "section", "row", "column",
            "heading", "paragraph", "text", "button",
            "sevk-link"
        };
        foreach (var tag in strayClosingTags)
        {
            result = TagScanner.ClosingPattern(tag).Replace(result, "");
        }

        foreach (var tag in new[] { "sevk-email", "sevk-body", "email", "mail", "body" })
        {
            result = TagScanner.ReplaceSelfClosing(result, tag, false, _ => "");
            result = TagScanner.ClosingPattern(tag).Replace(result, "");
        }

        var gapStyles = gapRules.Count > 0
            ? $"@media only screen and (max-width:479px){{{TagScanner.WrittenCodeBlocks(string.Join("", gapRules), held)}}}"
            : "";

        return (result.Trim(), gapStyles);
    }

    private static string ExpandBlock(Dictionary<string, string> attrs, string inner, List<HeldCodeBlock> held)
    {
        var written = new Dictionary<string, string>
        {
            ["template"] = TagScanner.WrittenCodeBlocks(attrs.GetValueOrDefault("template", ""), held),
            ["config"] = TagScanner.WrittenCodeBlocks(attrs.GetValueOrDefault("config", ""), held),
        };

        return TagScanner.HoldCodeBlocks(ProcessBlockTag(written, TagScanner.WrittenCodeBlocks(inner, held)), held);
    }

    private static string ProcessImagesOutsideAnchors(string content)
    {
        var output = new StringBuilder();
        var lastIndex = 0;
        var opening = AnchorOpen.Match(content);

        while (opening.Success)
        {
            var closingBracket = TagScanner.FindTagEnd(content, opening.Index + 2);
            if (closingBracket == -1)
            {
                break;
            }

            var closing = AnchorClose.Match(content, closingBracket + 1);
            var end = closing.Success ? closing.Index + closing.Length : content.Length;
            output.Append(ProcessImages(content.Substring(lastIndex, opening.Index - lastIndex), true))
                .Append(ProcessImages(content.Substring(opening.Index, end - opening.Index), false));
            lastIndex = end;
            opening = AnchorOpen.Match(content, end);
        }

        return output.Append(ProcessImages(content.Substring(lastIndex), true)).ToString();
    }

    private static string ProcessImages(string content, bool linkable) =>
        TagScanner.ReplaceSelfClosing(content, "image", false, attributes => ProcessImage(attributes, linkable));

    private static string ProcessImage(string attributes, bool linkable)
    {
        var attrs = ParseAttributes(attributes);
        var src = attrs.GetValueOrDefault("src", "");
        var alt = attrs.GetValueOrDefault("alt", "");
        attrs.TryGetValue("width", out var width);
        attrs.TryGetValue("height", out var height);

        var style = ExtractAllStyleAttributes(attrs);

        if (!style.ContainsKey("vertical-align"))
        {
            style["vertical-align"] = "middle";
        }
        if (!style.ContainsKey("max-width"))
        {
            style["max-width"] = "100%";
        }

        var styleStr = StyleToString(style);
        var widthValue = width is null ? "" : ReplaceFirst(width, "px");
        var heightValue = height is null ? "" : ReplaceFirst(height, "px");
        var widthAttr = widthValue.Length > 0 ? $@" width=""{widthValue}""" : "";
        var heightAttr = heightValue.Length > 0 ? $@" height=""{heightValue}""" : "";

        var image = $@"<img src=""{src}"" alt=""{alt}""{widthAttr}{heightAttr} style=""{styleStr}""{ClassAttribute(attrs)} />";

        var href = attrs.GetValueOrDefault("href", "");
        if (!linkable || href.Length == 0)
        {
            return image;
        }

        var target = attrs.GetValueOrDefault("target", "");
        return $@"<a href=""{href}"" target=""{(target.Length > 0 ? target : "_blank")}"" style=""text-decoration:none"">{image}</a>";
    }

    private static string ProcessDivider(string attributes)
    {
        var attrs = ParseAttributes(attributes);
        var style = ExtractAllStyleAttributes(attrs);
        var styleStr = StyleToString(style);
        var classStr = ClassAttribute(attrs);
        return $@"<hr style=""{styleStr}""{classStr} />";
    }

    private static string ProcessListItems(string content, RenderBudget budget)
    {
        budget.ChargeScanWork(content.Length);

        var open = new Stack<(string Tag, string Attributes, StringBuilder Parent)>();
        var parts = new StringBuilder();
        var cursor = 0;
        var position = 0;

        while (true)
        {
            var start = content.IndexOf('<', position);
            if (start == -1)
            {
                break;
            }

            if (IsListItemOpening(content, start))
            {
                var end = TagScanner.FindTagEnd(content, start + 3);
                if (end == -1)
                {
                    break;
                }

                parts.Append(content, cursor, start - cursor);
                open.Push((content.Substring(start, end + 1 - start), content.Substring(start + 3, end - start - 3), parts));
                parts = new StringBuilder();
                cursor = end + 1;
                position = cursor;
                continue;
            }

            if (!IsListItemClosing(content, start))
            {
                position = start + 1;
                continue;
            }

            position = start + 5;
            if (open.Count == 0)
            {
                continue;
            }

            var item = open.Pop();
            parts.Append(content, cursor, start - cursor);
            item.Parent.Append(ProcessListItem(ParseAttributes(item.Attributes), parts.ToString()));
            parts = item.Parent;
            cursor = position;
        }

        parts.Append(content, cursor, content.Length - cursor);

        while (open.Count > 0)
        {
            var item = open.Pop();
            item.Parent.Append(item.Tag).Append(parts);
            parts = item.Parent;
        }

        if (parts.Length > RenderBudget.MaxRenderOutput)
        {
            throw new ArgumentException($"Email markup expands beyond the maximum size of {RenderBudget.MaxRenderOutput} bytes");
        }

        return parts.ToString();
    }

    private static bool IsListItemOpening(string content, int start)
    {
        return content.Length - start >= 4
            && (content[start + 1] | 0x20) == 'l'
            && (content[start + 2] | 0x20) == 'i'
            && content[start + 3] is ' ' or '\t' or '\n' or '\r' or '\f' or '/' or '>';
    }

    private static bool IsListItemClosing(string content, int start)
    {
        return content.Length - start >= 5
            && content[start + 1] == '/'
            && (content[start + 2] | 0x20) == 'l'
            && (content[start + 3] | 0x20) == 'i'
            && content[start + 4] == '>';
    }

    private static string ProcessListItem(Dictionary<string, string> attrs, string inner)
    {
        var style = ExtractAllStyleAttributes(attrs);
        var styleStr = StyleToString(style);
        var classStr = ClassAttribute(attrs);
        return $@"<li style=""{styleStr}""{classStr}>{inner}</li>";
    }

    private static string ClassList(Dictionary<string, string> attrs, params string[] builtIn)
    {
        var classes = new List<string>(builtIn);
        foreach (var name in attrs.GetValueOrDefault("class", "").Split(ClassSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!classes.Contains(name))
            {
                classes.Add(name);
            }
        }

        return string.Join(" ", classes);
    }

    internal static string ClassAttribute(Dictionary<string, string> attrs)
    {
        var classes = ClassList(attrs);

        return classes.Length == 0 ? "" : $@" class=""{classes}""";
    }

    private static string ProcessContainer(Dictionary<string, string> attrs, string inner)
    {
        var style = ExtractAllStyleAttributes(attrs);
        var tdStyle = new Dictionary<string, string>();
        var tableStyle = new Dictionary<string, string>();

        var visualKeys = new HashSet<string>
        {
            "background-color", "background-image", "background-size", "background-position", "background-repeat",
            "border", "border-top", "border-right", "border-bottom", "border-left",
            "border-color", "border-width", "border-style",
            "border-radius", "border-top-left-radius", "border-top-right-radius",
            "border-bottom-left-radius", "border-bottom-right-radius",
            "padding", "padding-top", "padding-right", "padding-bottom", "padding-left"
        };

        foreach (var kvp in style)
        {
            if (visualKeys.Contains(kvp.Key))
                tdStyle[kvp.Key] = kvp.Value;
            else
                tableStyle[kvp.Key] = kvp.Value;
        }

        var hasBorderRadius = tdStyle.ContainsKey("border-radius") ||
                              tdStyle.ContainsKey("border-top-left-radius") ||
                              tdStyle.ContainsKey("border-top-right-radius") ||
                              tdStyle.ContainsKey("border-bottom-left-radius") ||
                              tdStyle.ContainsKey("border-bottom-right-radius");

        if (hasBorderRadius)
        {
            tableStyle["border-collapse"] = "separate";
        }

        if (tableStyle.TryGetValue("width", out var widthVal) && widthVal != "100%" && widthVal != "auto")
        {
            if (!tableStyle.ContainsKey("max-width"))
                tableStyle["max-width"] = widthVal;
            tableStyle["width"] = "100%";
        }

        var tableStyleStr = StyleToString(tableStyle);
        var tdStyleStr = StyleToString(tdStyle);

        return $@"<table width=""100%"" border=""0"" cellPadding=""0"" cellSpacing=""0"" role=""presentation"" style=""{tableStyleStr}""{ClassAttribute(attrs)}>
<tbody>
<tr style=""width:100%"">
<td style=""{tdStyleStr}"">{inner}</td>
</tr>
</tbody>
</table>";
    }

    private static string ProcessButton(Dictionary<string, string> attrs, string inner)
    {
        var href = attrs.GetValueOrDefault("href", "");
        href = href.Length > 0 ? href : "#";
        var style = ExtractAllStyleAttributes(attrs);

        var (paddingTop, paddingRight, paddingBottom, paddingLeft) = ParsePadding(style);

        var y = paddingTop + paddingBottom;
        var textRaise = PxToPt(y);

        var (plFontWidth, plSpaceCount) = ComputeFontWidthAndSpaceCount(paddingLeft);
        var (prFontWidth, prSpaceCount) = ComputeFontWidthAndSpaceCount(paddingRight);

        var buttonStyle = new Dictionary<string, string>
        {
            ["line-height"] = "100%",
            ["text-decoration"] = "none",
            ["display"] = "inline-block",
            ["max-width"] = "100%",
            ["mso-padding-alt"] = "0px"
        };

        foreach (var kvp in style)
        {
            buttonStyle[kvp.Key] = kvp.Value;
        }

        // set padding after the merge so the parsed per-side values win over a copied shorthand
        buttonStyle["padding-top"] = $"{paddingTop}px";
        buttonStyle["padding-right"] = $"{paddingRight}px";
        buttonStyle["padding-bottom"] = $"{paddingBottom}px";
        buttonStyle["padding-left"] = $"{paddingLeft}px";

        var styleStr = StyleToString(buttonStyle);

        var leftMsoSpaces = "";
        var rightMsoSpaces = "";

        for (int i = 0; i < plSpaceCount; i++)
        {
            leftMsoSpaces += "&#8202;";
        }

        for (int i = 0; i < prSpaceCount; i++)
        {
            rightMsoSpaces += "&#8202;";
        }

        return $@"<a href=""{href}"" target=""_blank"" style=""{styleStr}""{ClassAttribute(attrs)}><!--[if mso]><i style=""mso-font-width:{Math.Floor(plFontWidth * 100 + 0.5)}%;mso-text-raise:{textRaise}"" hidden>{leftMsoSpaces}</i><![endif]--><span style=""max-width:100%;display:inline-block;line-height:120%;mso-padding-alt:0px;mso-text-raise:{PxToPt(paddingBottom)}"">{inner}</span><!--[if mso]><i style=""mso-font-width:{Math.Floor(prFontWidth * 100 + 0.5)}%"" hidden>{rightMsoSpaces}&#8203;</i><![endif]--></a>";
    }

    private static (int, int, int, int) ParsePadding(Dictionary<string, string> style)
    {
        int pt = 0, pr = 0, pb = 0, pl = 0;

        if (style.TryGetValue("padding", out var padding))
        {
            var parts = Regex.Split(padding.Trim(), @"\s+");
            switch (parts.Length)
            {
                case 1:
                    {
                        var val = ParsePx(parts[0]);
                        pt = pr = pb = pl = val;
                        break;
                    }
                case 2:
                    {
                        var vertical = ParsePx(parts[0]);
                        var horizontal = ParsePx(parts[1]);
                        pt = vertical; pr = horizontal; pb = vertical; pl = horizontal;
                        break;
                    }
                case 3:
                    pt = ParsePx(parts[0]);
                    pr = ParsePx(parts[1]);
                    pb = ParsePx(parts[2]);
                    pl = ParsePx(parts[1]);
                    break;
                case 4:
                    pt = ParsePx(parts[0]);
                    pr = ParsePx(parts[1]);
                    pb = ParsePx(parts[2]);
                    pl = ParsePx(parts[3]);
                    break;
            }
        }
        if (style.TryGetValue("padding-top", out var ptv))
        {
            pt = ParsePx(ptv);
        }
        if (style.TryGetValue("padding-right", out var prv))
        {
            pr = ParsePx(prv);
        }
        if (style.TryGetValue("padding-bottom", out var pbv))
        {
            pb = ParsePx(pbv);
        }
        if (style.TryGetValue("padding-left", out var plv))
        {
            pl = ParsePx(plv);
        }

        return (pt, pr, pb, pl);
    }

    private static int ParsePx(string s)
    {
        var prefix = Regex.Match(s, @"^\s*[+-]?[0-9]+").Value;

        return int.TryParse(prefix, out var val) ? val : 0;
    }

    private static int PxToPt(int px)
    {
        return (int)Math.Floor((px * 3 + 2) / 4.0);
    }

    private static (double, int) ComputeFontWidthAndSpaceCount(int expectedWidth)
    {
        if (expectedWidth <= 0)
        {
            return (0, 0);
        }

        var spaceCount = Math.Clamp((int)Math.Ceiling(expectedWidth / 10.0), 1, 1000);
        return ((double)expectedWidth / spaceCount / 2.0, spaceCount);
    }

    private static string ProcessTag(string content, string tagName, Func<Dictionary<string, string>, string, string> processor, RenderBudget budget, bool rawAttrs = false)
    {
        var result = content;
        var nameLength = tagName.Length + 1;
        var openRe = TagScanner.OpeningPattern(tagName);
        var closeRe = TagScanner.ClosingPattern(tagName);

        for (var iteration = 0; iteration < RenderBudget.MaxTagIterations; iteration++)
        {
            budget.ChargeScanWork(result.Length);
            var matches = new List<(int Index, int Length)>();
            var position = 0;

            while (position <= result.Length)
            {
                var opening = openRe.Match(result, position);
                if (!opening.Success)
                {
                    break;
                }
                var closingBracket = TagScanner.FindTagEnd(result, opening.Index + nameLength);
                if (closingBracket == -1)
                {
                    break;
                }
                matches.Add((opening.Index, closingBracket + 1 - opening.Index));
                position = closingBracket + 1;
            }

            if (matches.Count == 0)
            {
                break;
            }

            var replacements = new List<(int Start, int End, string Text)>();
            var consumedUntil = 0;

            for (var i = 0; i < matches.Count; i++)
            {
                var match = matches[i];
                var start = match.Index;

                if (start < consumedUntil)
                {
                    continue;
                }

                var innerStart = match.Index + match.Length;
                var closing = closeRe.Match(result, innerStart);

                if (!closing.Success)
                {
                    budget.ChargeScanWork(result.Length - innerStart);
                    continue;
                }
                var closePos = closing.Index;
                budget.ChargeScanWork(closePos - innerStart);

                var inner = result.Substring(innerStart, closePos - innerStart);

                if (openRe.IsMatch(inner))
                {
                    continue;
                }

                var end = closePos + closing.Length;
                replacements.Add((start, end, processor(ParseAttributes(result.Substring(start + nameLength, match.Length - nameLength - 1), rawAttrs), inner)));
                consumedUntil = end;
            }

            if (replacements.Count == 0)
            {
                break;
            }

            var rebuilt = new StringBuilder();
            var cursor = 0;

            foreach (var r in replacements)
            {
                rebuilt.Append(result, cursor, r.Start - cursor);
                rebuilt.Append(r.Text);
                cursor = r.End;
                if (rebuilt.Length > RenderBudget.MaxRenderOutput)
                {
                    throw new ArgumentException($"Email markup expands beyond the maximum size of {RenderBudget.MaxRenderOutput} bytes");
                }
            }
            rebuilt.Append(result.Substring(cursor));
            var next = rebuilt.ToString();
            if (next == result)
            {
                break;
            }
            result = next;
        }

        return result;
    }

    private static readonly Regex AnchorOpen = TagScanner.OpeningPattern("a");
    private static readonly Regex AnchorClose = new("</a>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex OwnWidth = new(@"(?:^|;)\s*(?:min-|max-)?width\s*:", RegexOptions.Compiled);
    private static readonly char[] ClassSeparators = { ' ', '\t', '\n', '\f', '\r' };

    private static readonly HashSet<string> DepthTags = new()
    {
        "block", "section", "column", "row", "container", "heading", "paragraph",
        "text", "button", "link", "sevk-link", "list", "li", "codeblock"
    };

    private static void AssertMarkupDepth(string content)
    {
        var depths = new Dictionary<string, int>();
        var index = 0;

        while (index < content.Length)
        {
            var open = content.IndexOf('<', index);
            if (open < 0)
            {
                break;
            }
            var close = content.IndexOf('>', open + 1);
            if (close < 0)
            {
                break;
            }
            index = close + 1;

            var position = open + 1;
            var closing = content[position] == '/';
            if (closing)
            {
                position++;
            }
            var nameEnd = position;
            while (nameEnd < close && IsTagNameChar(content[nameEnd]))
            {
                nameEnd++;
            }
            var name = content.Substring(position, nameEnd - position).ToLowerInvariant();
            if (!DepthTags.Contains(name) || !IsTagNameEnd(content[nameEnd]))
            {
                continue;
            }

            depths.TryGetValue(name, out var depth);
            if (closing)
            {
                if (depth > 0)
                {
                    depths[name] = depth - 1;
                }
            }
            else if (content[close - 1] != '/')
            {
                depth++;
                if (depth > RenderBudget.MaxMarkupDepth)
                {
                    throw new ArgumentException($"Email markup nesting exceeds the maximum depth of {RenderBudget.MaxMarkupDepth}");
                }
                depths[name] = depth;
            }
        }
    }

    private static bool IsTagNameChar(char c)
    {
        return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '-';
    }

    private static bool IsTagNameEnd(char c)
    {
        return c is ' ' or '\t' or '\n' or '\f' or '\r' or '/' or '>';
    }
}
