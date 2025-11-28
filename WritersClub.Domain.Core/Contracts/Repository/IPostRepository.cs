
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Core.Contracts.Repository
{
    public interface IPostRepository
    {
        ShowPostDto GetById(int id);
        List<ShowPostDto> GetPostsByWriterId(int writerId);
        bool Update(ShowPostDto dto);
        int GetWriterIdByPostId(int postId);
        bool DeletePost(int postId);
        List<ShowPostDto> GetFilteredPosts(PostFilterDto dto);

    }
}
