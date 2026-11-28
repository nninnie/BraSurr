namespace BraSurr.Utils;

// Rollerna finns på ett ställe, så att stavningen alltid blir rätt.
public static class Roles
{
    public const string Admin = "Admin";
    public const string Moderator = "Moderator";

    // Används i [Authorize(Roles = ...)] för det som både admin och moderatorer får göra.
    public const string Staff = Admin + "," + Moderator;
}
