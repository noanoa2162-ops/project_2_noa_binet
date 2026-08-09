using HtmlQueryEngine;
using Xunit;

namespace HtmlQueryEngine.Tests;

public sealed class HtmlSerializerTests
{
    private readonly HtmlSerializer _serializer = new();

    [Fact]
    public void Serialize_BuildsSiblingElementsAfterClosingTag()
    {
        var document = _serializer.Serialize("<main><p>First</p><p>Second</p></main>");

        var main = Assert.Single(document.Children);
        Assert.Equal("main", main.Name);
        Assert.Collection(
            main.Children,
            first => Assert.Equal("First", first.InnerHtml),
            second => Assert.Equal("Second", second.InnerHtml));
    }

    [Fact]
    public void Serialize_ExtractsIdClassesAndOtherAttributes()
    {
        var document = _serializer.Serialize(
            "<article id='intro' class='card featured' data-owner='noa'>Content</article>");

        var article = Assert.Single(document.Children);
        Assert.Equal("intro", article.Id);
        Assert.Equal(new[] { "card", "featured" }, article.Classes);
        Assert.Contains("data-owner=noa", article.Attributes);
    }

    [Fact]
    public void Serialize_LeavesVoidElementWithoutChangingTheParentScope()
    {
        var document = _serializer.Serialize("<main><img src='cover.png'><span>After image</span></main>");

        var main = Assert.Single(document.Children);
        Assert.Collection(
            main.Children,
            image => Assert.Equal("img", image.Name),
            span => Assert.Equal("After image", span.InnerHtml));
    }

    [Fact]
    public void QuerySelector_MatchesTagIdAndMultipleClasses()
    {
        var document = _serializer.Serialize(
            "<main id='portfolio'><article class='card featured'>A</article><article class='card'>B</article></main>");

        var result = Assert.Single(document.QuerySelector("main#portfolio article.card.featured"));
        Assert.Equal("A", result.InnerHtml);
    }

    [Fact]
    public void QuerySelector_UsesARealDescendantRelationship()
    {
        var document = _serializer.Serialize("<div class='card'><span>Inside</span></div><span>Outside</span>");

        var result = Assert.Single(document.QuerySelector("div.card span"));
        Assert.Equal("Inside", result.InnerHtml);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-real-html-tag")]
    [InlineData("div>>span")]
    public void SelectorParse_RejectsEmptyOrUnsupportedSelectors(string selector)
    {
        var exception = Record.Exception(() => Selector.Parse(selector));
        Assert.True(exception is ArgumentException or FormatException);
    }
}
