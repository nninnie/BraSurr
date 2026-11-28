using BraSurr.Utils;

namespace BraSurr;

[TestClass]
public sealed class SearchTextTests
{
    [TestMethod]
    public void ToLikePattern_EscapesSpecialCharacters()
    {
        Assert.AreEqual(@"%100\%%", SearchText.ToLikePattern("100%"));
        Assert.AreEqual(@"%lisa\_k%", SearchText.ToLikePattern("lisa_k"));
    }

    [TestMethod]
    public void Snippet_RemovesQuoteTags()
    {
        Assert.AreEqual("gammalt nytt", SearchText.Snippet("[citat=lisa_k]gammalt[/citat]nytt", "nytt"));
    }

    [TestMethod]
    public void Snippet_CutsLongTextAroundMatch()
    {
        var text = new string('a', 300) + " gädda " + new string('b', 300);

        var snippet = SearchText.Snippet(text, "gädda");

        Assert.Contains("gädda", snippet);
        Assert.StartsWith("…", snippet);
        Assert.EndsWith("…", snippet);
    }
}
