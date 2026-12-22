namespace Blog.api.Domain;

public class Comment : BaseEntity
{
    public string? Body { get; set; }
    public Person? Author { get; set; }
    public int? AuthorId { get; set; }
    // init :A comment cannot be moved to another article after creation 
    public int ArticleId { get; init; }
    public string? GuestName { get; set; }

    public Article? Article { get; set; }





}
