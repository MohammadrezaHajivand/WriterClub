using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Application.AppService;

public class CommentAppService : ICommentAppService
{
    private readonly ICommentService _commentService;

    public CommentAppService(ICommentService commentService)
    {
        _commentService = commentService;
    }

    public void AddComment(int postId, CommentDto dto)
    {
        _commentService.AddComment(postId, dto);
    }

    public List<CommentDto> ShowCommentsByPostId(int postId)
    {
        return _commentService.GetCommentsByPostId(postId);
    }
}
