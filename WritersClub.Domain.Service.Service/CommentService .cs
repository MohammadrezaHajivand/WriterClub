
using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Service.Service;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepo;

    public CommentService(ICommentRepository commentRepo)
    {
        _commentRepo = commentRepo;
    }

    public void AddComment(int postId, CommentDto dto)
    {
        _commentRepo.AddComment(postId, dto);
    }

    public List<CommentDto> GetCommentsByPostId(int postId)
    {
        return _commentRepo.GetCommentsByPostId(postId);
    }
}
