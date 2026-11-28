using System.Text.RegularExpressions;

namespace BraSurr.Utils;

public static class SearchText
{
    // Gör om sökordet till ett LIKE-mönster: "%ord%".
    // Tecknen % och _ betyder något speciellt i LIKE, så de skrivs med \ framför.
    public static string ToLikePattern(string query)
    {
        var escaped = query.Replace("\\", "\\\\").Replace("%", @"\%").Replace("_", @"\_");
        return $"%{escaped}%";
    }

    // Ett kort utdrag runt träffen, så att man ser varför inlägget kom med.
    public static string Snippet(string text, string query, int length = 160)
    {
        // Citat-taggarna tas bort, de behövs inte i ett utdrag.
        var clean = Regex.Replace(text, @"\[/?citat(=[^\]]*)?\]", " ");
        clean = Regex.Replace(clean, @"\s+", " ").Trim();

        if (clean.Length <= length)
        {
            return clean;
        }

        var index = clean.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        var start = Math.Max(0, Math.Min(index - length / 3, clean.Length - length));
        var snippet = clean.Substring(start, length).Trim();

        return (start > 0 ? "…" : "") + snippet + (start + length < clean.Length ? "…" : "");
    }
}
