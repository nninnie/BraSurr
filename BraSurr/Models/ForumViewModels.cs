namespace BraSurr.Models;

// Klasserna här är bara till för vyerna. De sparas inte i databasen.

// Det senaste inlägget i en kategori eller tråd.
public class LatestPost
{
    public int SubjectId { get; set; }
    public string SubjectTitle { get; set; } = "";
    public string? AuthorName { get; set; }
    public DateTime Date { get; set; }
}

// En rad på startsidan.
public class CategoryRow
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Section { get; set; } = "";
    public int SubjectCount { get; set; }
    public int PostCount { get; set; }
    public LatestPost? Latest { get; set; }
}

// En rad i trådlistan i en kategori.
public class SubjectRow
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? AuthorName { get; set; }
    public int ReplyCount { get; set; }
    public DateTime LastActivity { get; set; }
    public string? LastPosterName { get; set; }
    public bool IsPinned { get; set; }
    public bool IsLocked { get; set; }
}

public class CategoryPageViewModel
{
    public Category Category { get; set; } = null!;
    public List<SubjectRow> Subjects { get; set; } = new();
    public Utils.Sorted Sorted { get; set; }
    public PagerModel Pager { get; set; } = new();
}

// Ett inlägg i en tråd. Nummer 1 är trådstarten, resten är svar.
public class PostView
{
    public int Number { get; set; }
    public int? ReplyId { get; set; }
    public string? AuthorName { get; set; }
    public string? AuthorId { get; set; }
    public DateTime? AuthorJoined { get; set; }
    public int AuthorPostCount { get; set; }
    public string? AuthorRole { get; set; }
    public DateTime Date { get; set; }
    public string BodyText { get; set; } = "";
}

public class ThreadPageViewModel
{
    public Subject Subject { get; set; } = null!;
    public List<PostView> Posts { get; set; } = new();
    public int TotalPosts { get; set; }
    public PagerModel Pager { get; set; } = new();

    // Fylls i när man klickar på Citera, så att citatet hamnar i svarsrutan.
    public string QuoteText { get; set; } = "";
}

public class MemberViewModel
{
    public AppUser User { get; set; } = null!;
    public string? Role { get; set; }
    public int PostCount { get; set; }
    public List<SubjectRow> LatestSubjects { get; set; } = new();
}

// Det som sidbläddringen (_Pager) behöver veta.
public class PagerModel
{
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public string Controller { get; set; } = "";
    public string Action { get; set; } = "";
    public Dictionary<string, string> RouteValues { get; set; } = new();
}

// En träff i sökningen. Kan vara en trådstart eller ett svar.
public class SearchHit
{
    public int SubjectId { get; set; }
    public string SubjectTitle { get; set; } = "";
    public string CategoryTitle { get; set; } = "";
    public string? AuthorName { get; set; }
    public DateTime Date { get; set; }
    public int PostNumber { get; set; }
    public string Snippet { get; set; } = "";
}

public class SearchViewModel
{
    public string Query { get; set; } = "";
    public List<SearchHit> Hits { get; set; } = new();
    public int TotalHits { get; set; }
    public PagerModel Pager { get; set; } = new();
}

// En rad på modereringssidan.
public class ReportRow
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string SubjectTitle { get; set; } = "";
    public int PostNumber { get; set; }
    public string? PostAuthorName { get; set; }
    public string PostText { get; set; } = "";
    public string Reason { get; set; } = "";
    public string? ReporterName { get; set; }
    public DateTime Date { get; set; }
}
