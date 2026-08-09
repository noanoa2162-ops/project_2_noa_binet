using System.Text.Json;

namespace HtmlQueryEngine;

public sealed class HtmlHelper
{
    private static readonly Lazy<HtmlHelper> LazyInstance = new(() => new HtmlHelper());

    private HtmlHelper()
    {
        AllTags = LoadTagSet("HtmlTags.json");
        VoidTags = LoadTagSet("HtmlVoidTags.json");
    }

    public static HtmlHelper Instance => LazyInstance.Value;

    public IReadOnlySet<string> AllTags { get; }

    public IReadOnlySet<string> VoidTags { get; }

    private static IReadOnlySet<string> LoadTagSet(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, fileName);
        if (!File.Exists(path))
        {
            path = Path.Combine(Directory.GetCurrentDirectory(), fileName);
        }

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Required HTML metadata file was not found: {fileName}", path);
        }

        var tags = JsonSerializer.Deserialize<string[]>(File.ReadAllText(path));
        if (tags is null || tags.Length == 0)
        {
            throw new InvalidDataException($"HTML metadata file is empty or invalid: {fileName}");
        }

        return new HashSet<string>(tags, StringComparer.OrdinalIgnoreCase);
    }
}
