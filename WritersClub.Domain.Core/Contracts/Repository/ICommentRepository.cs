
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Core.Contracts.Repository
{
    public interface ICommentRepository
    {
        void AddComment(int postId, CommentDto dto);
        List<CommentDto> GetCommentsByPostId(int postId);
    }
}
