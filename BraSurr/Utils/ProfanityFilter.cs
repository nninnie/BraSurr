
namespace BraSurr.Utils;

public class ProfanityFilter
{

    private static HashSet<string> BadWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "fan"
    };

    public static bool ContainsProfanity(string str)
    {

        var words = str.Split(new []{ ' ', ',', '.','!','?',':',';','-','_','\n', });

        return words.Any(w => BadWords.Contains(w));
    }
}