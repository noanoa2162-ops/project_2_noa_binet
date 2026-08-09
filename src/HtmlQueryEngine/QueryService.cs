namespace HtmlQueryEngine;

public sealed class QueryService
{
    public HashSet<HtmlElement> FindElements(HtmlElement root, Selector selector)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(selector);

        var results = new HashSet<HtmlElement>();
        FindElementsRecursive(root, selector, includeScope: true, results);
        return results;
    }

    private static void FindElementsRecursive(
        HtmlElement scope,
        Selector selector,
        bool includeScope,
        ISet<HtmlElement> results)
    {
        var candidates = includeScope
            ? scope.Descendants()
            : scope.Children.SelectMany(child => child.Descendants());

        var matches = candidates.Where(element => IsMatch(element, selector)).ToList();
        if (selector.Child is null)
        {
            foreach (var match in matches)
            {
                results.Add(match);
            }

            return;
        }

        foreach (var match in matches)
        {
            FindElementsRecursive(match, selector.Child, includeScope: false, results);
        }
    }

    private static bool IsMatch(HtmlElement element, Selector selector)
    {
        if (selector.TagName is not null &&
            !element.Name.Equals(selector.TagName, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (selector.Id is not null && !string.Equals(element.Id, selector.Id, StringComparison.Ordinal))
        {
            return false;
        }

        return selector.Classes.All(element.Classes.Contains);
    }
}
