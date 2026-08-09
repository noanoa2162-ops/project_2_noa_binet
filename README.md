# HTML Query Engine

A small .NET 8 engine that parses a practical subset of HTML into an object tree and searches it with CSS-style selectors. It demonstrates tree construction, breadth-first traversal, recursive matching, extension methods, and defensive input handling without delegating the core exercise to a browser DOM library.

Originally developed in November 2025. Parser correctness fixes, automated tests, CI, and portfolio documentation were added in August 2026.

## What it does

1. Tokenizes HTML markup and text.
2. Builds a parent/child element tree.
3. Extracts IDs, classes, and additional attributes.
4. Treats HTML void elements such as `img`, `input`, and `br` correctly.
5. Parses selector chains such as `main#portfolio article.card.featured`.
6. Searches descendants recursively and returns unique matches.

Supported selector segments include:

- tag: `article`
- ID: `#portfolio`
- class: `.card`
- combinations: `article#intro.card.featured`
- descendant chains: `main article .title`

## Architecture

```text
HTML string
    |
    v
HtmlSerializer --> HtmlElement tree
                         |
selector string --> Selector parser
                         |
                         v
                   QueryService
                         |
                         v
                  matching elements
```

The original implementation supplied the tree model, serializer, selector model, query service, traversal methods, and URL loader. The portfolio hardening retained that design while fixing closing-tag traversal, correcting invalid tag metadata, validating selectors and URLs, and making file loading deterministic.

## Run locally

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
dotnet run --project src/HtmlQueryEngine/HtmlQueryEngine.csproj
```

## Tests

```bash
dotnet test tests/HtmlQueryEngine.Tests/HtmlQueryEngine.Tests.csproj
```

The suite covers sibling tree construction, attributes, void elements, combined selectors, descendant semantics, and invalid selectors. GitHub Actions restores, builds, tests, and runs the example on every push and pull request.

## Project structure

```text
src/HtmlQueryEngine/          parser, tree model, query engine, and console example
tests/HtmlQueryEngine.Tests/  xUnit tests
.github/workflows/ci.yml      automated build and test workflow
```

## Scope

This is an educational query engine, not a standards-complete HTML5 parser. It intentionally supports a useful subset of markup and selectors so the tree and matching algorithms remain visible in the code. For production-grade parsing of arbitrary web pages, use a maintained HTML parser with full standards and security coverage.
