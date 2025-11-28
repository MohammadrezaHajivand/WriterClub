namespace WritersClub.Domain.Core.Dto;

public class ShowPostDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string? ImagePath { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Writer { get; set; }
    public int WriterId { get; set; }
    public string Category { get; set; }
    public List<CommentDto> Comments { get; set; }
}
