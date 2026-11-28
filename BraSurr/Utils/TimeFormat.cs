using System.Globalization;

namespace BraSurr.Utils;

public static class TimeFormat
{
    private static readonly CultureInfo Swedish = new("sv-SE");

    // Visar "i dag 09:12", "i går 14:03" eller "3 nov. 2026".
    public static string Show(DateTime date)
    {
        var today = DateTime.Today;

        if (date.Date == today)
        {
            return $"i dag {date:HH:mm}";
        }

        if (date.Date == today.AddDays(-1))
        {
            return $"i går {date:HH:mm}";
        }

        return date.ToString("d MMM yyyy", Swedish);
    }
}
