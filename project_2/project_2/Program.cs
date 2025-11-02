using System;
using System.Linq;
using System.Threading.Tasks;
using project_2;

Console.WriteLine("=== HTML Serializer Project ===\n");

await Example1_LoadFromWeb();
Example2_SimpleHtml();
Example3_CssQueries();

Console.WriteLine("\n=== Program Finished ===");
Console.ReadKey();

static async Task Example1_LoadFromWeb()
{
    Console.WriteLine("--- Example 1: Load HTML from Web ---");
    try
    {
        var htmlService = new HtmlService();
        var serializer = new HtmlSerializer();
        Console.WriteLine("Loading HTML from example.com...");
        var html = await htmlService.Load("https://example.com");
        if (html != null)
        {
            var root = serializer.Serialize(html);
            Console.WriteLine("HTML loaded and parsed successfully!");
            Console.WriteLine($"  Root element: {root.Name}");
            Console.WriteLine($"  Total descendants: {root.Descendants().Count()}");
        }
        else
        {
            Console.WriteLine("Failed to load HTML");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    Console.WriteLine();
}

static void Example2_SimpleHtml()
{
    Console.WriteLine("--- Example 2: Parse Simple HTML ---");

    string html = "<html><head><title>My Page</title></head><body>" +
                  "<div id='container' class='main-content'>" +
                  "<h1>Hello World</h1>" +
                  "<p class='text'>This is a paragraph.</p>" +
                  "<div class='box'><span>Nested content</span></div>" +
                  "</div></body></html>";

    var serializer = new HtmlSerializer();
    var root = serializer.Serialize(html);

    Console.WriteLine("HTML parsed successfully!");
    Console.WriteLine($"  Root element: {root.Name}");
    Console.WriteLine($"  Children count: {root.Children.Count}");

    Console.WriteLine("\n  All elements:");
    foreach (var element in root.Descendants())
    {
        string idInfo = !string.IsNullOrEmpty(element.Id) ? $" id='{element.Id}'" : "";
        string classInfo = element.Classes.Count > 0 ? $" class='{string.Join(" ", element.Classes)}'" : "";
        Console.WriteLine($"    <{element.Name}{idInfo}{classInfo}>");
    }
    Console.WriteLine();
}

static void Example3_CssQueries()
{
    Console.WriteLine("--- Example 3: CSS Queries ---");

    string html = "<html><body>" +
                  "<div id='main' class='container'>" +
                  "<h1 class='title'>Title</h1>" +
                  "<p class='text'>Paragraph 1</p>" +
                  "<p class='text highlight'>Paragraph 2</p>" +
                  "<div class='box'><span class='text'>Nested text</span></div>" +
                  "</div></body></html>";

    var serializer = new HtmlSerializer();
    var root = serializer.Serialize(html);

    Console.WriteLine("\n1. Query: #main");
    var mainDiv = root.QuerySelector("#main");
    Console.WriteLine($"   Found {mainDiv.Count()} elements");

    Console.WriteLine("\n2. Query: .text");
    var textElements = root.QuerySelector(".text");
    Console.WriteLine($"   Found {textElements.Count()} elements");

    Console.WriteLine("\n3. Query: p");
    var paragraphs = root.QuerySelector("p");
    Console.WriteLine($"   Found {paragraphs.Count()} elements");

    Console.WriteLine("\n4. Query: div .text");
    var divText = root.QuerySelector("div .text");
    Console.WriteLine($"   Found {divText.Count()} elements");

    Console.WriteLine("\n5. Query: div#main p.text");
    var complexQuery = root.QuerySelector("div#main p.text");
    Console.WriteLine($"   Found {complexQuery.Count()} elements");

    Console.WriteLine();
}