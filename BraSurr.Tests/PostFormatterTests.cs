using BraSurr.Utils;

namespace BraSurr;

[TestClass]
public sealed class PostFormatterTests
{
    private static string Html(string text) => PostFormatter.ToHtml(text).ToString()!;

    [TestMethod]
    public void ToHtml_EncodesHtml()
    {
        var html = Html("<script>alert('hej')</script>");

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [TestMethod]
    public void ToHtml_MakesQuoteToBlockquote()
    {
        var html = Html("[citat=lisa_k]Mogel?[/citat]Nej, mjoldagg.");

        Assert.Contains("<blockquote class=\"quote\"><small>Citat: lisa_k</small>Mogel?</blockquote>", html);
        Assert.EndsWith("Nej, mjoldagg.", html);
    }

    [TestMethod]
    public void ToHtml_HandlesQuoteInsideQuote()
    {
        var html = Html("[citat=a][citat=b]inre[/citat]yttre[/citat]svar");

        Assert.AreEqual(2, html.Split("<blockquote").Length - 1);
        Assert.DoesNotContain("[citat", html);
    }

    [TestMethod]
    public void ToHtml_TurnsNewLinesIntoBr()
    {
        Assert.AreEqual("rad 1<br>rad 2", Html("rad 1\nrad 2"));
    }

    [TestMethod]
    public void Quote_RemovesOldQuotes()
    {
        var quote = PostFormatter.Quote("v70fan", "[citat=lisa_k]gammalt[/citat]Mitt svar");

        Assert.AreEqual("[citat=v70fan]Mitt svar[/citat]\n", quote);
    }
}
