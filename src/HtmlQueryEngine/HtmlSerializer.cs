using System.Text.RegularExpressions;

namespace HtmlQueryEngine;

public sealed partial class HtmlSerializer
{
    private readonly HtmlHelper _htmlHelper;

    public HtmlSerializer()
        : this(HtmlHelper.Instance)
    {
    }

    internal HtmlSerializer(HtmlHelper htmlHelper)
    {
        _htmlHelper = htmlHelper;
    }

    public HtmlElement Serialize(string html)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(html);
        return BuildTree(SplitToTokens(html));
    }

    private static IReadOnlyList<string> SplitToTokens(string html) =>
        HtmlTokenRegex()
            .Matches(html)
            .Select(match => match.Value.Trim())
            .Where(token => token.Length > 0)
            .ToList();

    private HtmlElement BuildTree(IEnumerable<string> tokens)
    {
        var root = new HtmlElement { Name = "root" };
        var current = root;

        foreach (var token in tokens)
        {
            if (!token.StartsWith('<') || !token.EndsWith('>'))
            {
                if (current != root)
                {
                    current.InnerHtml = string.IsNullOrEmpty(current.InnerHtml)
                        ? token
                        : $"{current.InnerHtml} {token}";
                }

                continue;
            }

            var tagContent = token[1..^1].Trim();
            if (tagContent.Length == 0 || tagContent.StartsWith('!') || tagContent.StartsWith('?'))
            {
                continue;
            }

            if (tagContent.StartsWith('/'))
            {
                var closingName = tagContent[1..]
                    .Trim()
                    .Split([' ', '>'], StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault();

                while (current != root &&
                       !string.Equals(current.Name, closingName, StringComparison.OrdinalIgnoreCase))
                {
                    current = current.Parent ?? root;
                }

                if (current != root)
                {
                    current = current.Parent ?? root;
                }

                continue;
            }

            var isExplicitlySelfClosing = tagContent.EndsWith('/');
            var normalizedTag = tagContent.TrimEnd('/').Trim();
            var separatorIndex = normalizedTag.IndexOfAny([' ', '\t', '\r', '\n']);
            var tagName = (separatorIndex >= 0 ? normalizedTag[..separatorIndex] : normalizedTag).ToLowerInvariant();

            if (!_htmlHelper.AllTags.Contains(tagName))
            {
                continue;
            }

            var element = new HtmlElement
            {
                Name = tagName,
                Parent = current,
            };

            var attributes = separatorIndex >= 0 ? normalizedTag[(separatorIndex + 1)..] : string.Empty;
            ParseAttributes(attributes, element);
            current.Children.Add(element);

            if (!isExplicitlySelfClosing && !_htmlHelper.VoidTags.Contains(tagName))
            {
                current = element;
            }
        }

        return root;
    }

    private static void ParseAttributes(string attributeText, HtmlElement element)
    {
        foreach (Match match in AttributeRegex().Matches(attributeText))
        {
            var name = match.Groups["name"].Value;
            var value = match.Groups["double"].Success
                ? match.Groups["double"].Value
                : match.Groups["single"].Success
                    ? match.Groups["single"].Value
                    : match.Groups["bare"].Value;

            if (name.Equals("id", StringComparison.OrdinalIgnoreCase))
            {
                element.Id = value;
            }
            else if (name.Equals("class", StringComparison.OrdinalIgnoreCase))
            {
                element.Classes.AddRange(value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            }
            else
            {
                element.Attributes.Add(value.Length == 0 ? name : $"{name}={value}");
            }
        }
    }

    [GeneratedRegex(@"<[^>]+>|[^<]+")]
    private static partial Regex HtmlTokenRegex();

    [GeneratedRegex("""(?<name>[\w:-]+)(?:\s*=\s*(?:"(?<double>[^"]*)"|'(?<single>[^']*)'|(?<bare>[^\s'"=<>`]+)))?""")]
    private static partial Regex AttributeRegex();
}
