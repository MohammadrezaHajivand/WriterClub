
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Core.Contracts.Service;

public interface IPostService
{
    ShowPostDto GetById(int id);
    public List<ShowPostDto> GetPostsByWriterId(int writerId);
    bool Update(ShowPostDto dto);
    int GetWriterIdByPostId(int postId);
    bool Delete(int id);
    List<ShowPostDto> GetFilteredPosts(PostFilterDto dto);

}
