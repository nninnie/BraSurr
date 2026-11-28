namespace BraSurr.Utils;

public static class Paging
{
    public const int SubjectsPerPage = 20;
    public const int PostsPerPage = 15;

    // Hur många sidor det blir. Minst en sida, även om listan är tom.
    public static int TotalPages(int count, int pageSize)
    {
        return Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
    }

    // Ser till att sidnumret ligger mellan 1 och sista sidan.
    public static int Clamp(int page, int totalPages)
    {
        return Math.Min(Math.Max(page, 1), totalPages);
    }
}
