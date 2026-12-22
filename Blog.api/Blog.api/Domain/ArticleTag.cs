namespace Blog.api.Domain;

public class ArticleTag : BaseEntity
{
    public int ArticleId { get; init; }
    public Article? Article { get; set; }


}
