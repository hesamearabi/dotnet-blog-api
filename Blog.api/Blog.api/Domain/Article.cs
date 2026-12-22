namespace Blog.api.Domain;

public class Article : BaseEntity
{
    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public Person Author { get; set; } = null!;
    public int AuthorId { get; set; }
    public List<Comment> Comments { get; set; } = [];




}
