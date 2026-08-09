namespace HtmlQueryEngine;

public sealed class HtmlElement
{
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<string> Attributes { get; } = [];

    public List<string> Classes { get; } = [];

    public string InnerHtml { get; set; } = string.Empty;

    public HtmlElement? Parent { get; set; }

    public List<HtmlElement> Children { get; } = [];

    public IEnumerable<HtmlElement> Descendants()
    {
        var queue = new Queue<HtmlElement>();
        queue.Enqueue(this);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;

            foreach (var child in current.Children)
            {
                queue.Enqueue(child);
            }
        }
    }

    public IEnumerable<HtmlElement> Ancestors()
    {
        var current = Parent;
        while (current is not null)
        {
            yield return current;
            current = current.Parent;
        }
    }
}
