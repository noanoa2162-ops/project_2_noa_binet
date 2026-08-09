using HtmlQueryEngine;

const string html = """
    <html>
      <body>
        <main id="portfolio" class="container">
          <h1 class="title">Projects</h1>
          <article class="card featured"><span>HTML Query Engine</span></article>
          <article class="card"><span>Portfolio API</span></article>
        </main>
      </body>
    </html>
    """;

var document = new HtmlSerializer().Serialize(html);
var cards = document.QuerySelector("main#portfolio article.card").ToList();

Console.WriteLine("HTML Query Engine");
Console.WriteLine($"Parsed elements: {document.Descendants().Count() - 1}");
Console.WriteLine($"Matching cards: {cards.Count}");
