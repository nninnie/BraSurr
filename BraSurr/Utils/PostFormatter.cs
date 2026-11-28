using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;

namespace BraSurr.Utils;

// Gör om texten i ett inlägg till HTML.
// Citat skrivs som [citat=namn]text[/citat], precis som på Flashback.
public static class PostFormatter
{
    // Hittar det innersta citatet, alltså ett citat som inte har ett nytt [citat= inuti sig.
    private static readonly Regex InnermostQuote = new(
        @"\[citat=([a-zA-Z0-9_]{1,20})\]((?:(?!\[citat=).)*?)\[/citat\](\r?\n)?",
        RegexOptions.Singleline | RegexOptions.IgnoreCase);

    public static IHtmlContent ToHtml(string text)
    {
        // 1. Först kodas all text, så att ingen kan skriva in egen HTML eller script.
        var html = WebUtility.HtmlEncode(text.Trim());

        // 2. Sedan byts citaten ut, inifrån och ut, så att citat i citat också fungerar.
        string before;
        do
        {
            before = html;
            html = InnermostQuote.Replace(html, match =>
                $"<blockquote class=\"quote\"><small>Citat: {match.Groups[1].Value}</small>{match.Groups[2].Value.Trim()}</blockquote>");
        } while (html != before);

        // 3. Till sist blir radbrytningar <br>.
        html = html.Replace("\r\n", "\n").Replace("\n", "<br>");

        return new HtmlString(html);
    }

    // Texten som läggs i svarsrutan när man klickar på Citera.
    // Gamla citat tas bort, så att det bara blir ett citat i taget.
    public static string Quote(string authorName, string text)
    {
        var withoutQuotes = text;
        string before;
        do
        {
            before = withoutQuotes;
            withoutQuotes = InnermostQuote.Replace(withoutQuotes, "");
        } while (withoutQuotes != before);

        return $"[citat={authorName}]{withoutQuotes.Trim()}[/citat]\n";
    }
}
