namespace Blog.api.Domain;

public class Person : BaseEntity
{
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public string? ImageUrl { get; set; }
    public string? Bio {  get; set; }
    public string PasswordHash { get; set; } = null!;
}
