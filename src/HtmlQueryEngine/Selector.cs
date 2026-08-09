using System.Text.RegularExpressions;

namespace HtmlQueryEngine;

public sealed partial class Selector
{
    public string? TagName { get; private set; }

    public string? Id { get; private set; }

    public List<string> Classes { get; } = [];

    public Selector? Parent { get; private set; }

    public Selector? Child { get; private set; }

    public static Selector Parse(string query)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        Selector? root = null;
        Selector? current = null;

        foreach (var part in query.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var next = ParsePart(part);
            if (root is null)
            {
                root = next;
            }
            else
            {
                current!.Child = next;
                next.Parent = current;
            }

            current = next;
        }

        return root!;
    }

    private static Selector ParsePart(string part)
    {
        var match = SelectorPartRegex().Match(part);
        if (!match.Success || match.Length != part.Length)
        {
            throw new FormatException($"Unsupported selector segment: {part}");
        }

        var selector = new Selector();
        if (match.Groups["tag"].Success)
        {
            var tagName = match.Groups["tag"].Value.ToLowerInvariant();
            if (!HtmlHelper.Instance.AllTags.Contains(tagName))
            {
                throw new FormatException($"Unknown HTML tag in selector: {tagName}");
            }

            selector.TagName = tagName;
        }

        if (match.Groups["id"].Success)
        {
            selector.Id = match.Groups["id"].Value;
        }

        foreach (Match classMatch in ClassRegex().Matches(match.Groups["classes"].Value))
        {
            selector.Classes.Add(classMatch.Groups["class"].Value);
        }

        if (selector.TagName is null && selector.Id is null && selector.Classes.Count == 0)
        {
            throw new FormatException($"Selector segment has no criteria: {part}");
        }

        return selector;
    }

    [GeneratedRegex(@"^(?<tag>[A-Za-z][\w-]*)?(?:#(?<id>[\w-]+))?(?<classes>(?:\.[\w-]+)*)$")]
    private static partial Regex SelectorPartRegex();

    [GeneratedRegex(@"\.(?<class>[\w-]+)")]
    private static partial Regex ClassRegex();
}
