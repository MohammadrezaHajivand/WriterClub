using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;
using WritersClub.Infrastructure.EFCore.Persistence;

namespace WritersClub.Infrastructure.EFCore.Repositories;

public class CommentRepository(AppDbContext _context) : ICommentRepository
{
    public void AddComment(int postId, CommentDto dto)
    {
        var comment = new Comment
        {
            PostId = postId,
            UserName = dto.UserName,
            Text = dto.Text,
            CreatedAt = DateTime.Now
        };

        _context.Comments.Add(comment);
        _context.SaveChanges();
    }

    public List<CommentDto> GetCommentsByPostId(int postId)
    {
        return _context.Comments
            .Where(c => c.PostId == postId)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                UserName = c.UserName,
                Text = c.Text,
                CreatedAt = c.CreatedAt
            })
            .ToList();
    }
}
