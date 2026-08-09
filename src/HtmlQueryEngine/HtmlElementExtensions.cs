namespace HtmlQueryEngine;

public static class HtmlElementExtensions
{
    public static IEnumerable<HtmlElement> QuerySelector(
        this HtmlElement element,
        string selectorString)
    {
        ArgumentNullException.ThrowIfNull(element);

        var selector = Selector.Parse(selectorString);
        return new QueryService().FindElements(element, selector);
    }
}
