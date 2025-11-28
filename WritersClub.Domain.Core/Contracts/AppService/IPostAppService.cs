
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Core.Contracts.AppService;

public interface IPostAppService
{
    ShowPostDto ShowPostById(int id);

    List<ShowPostDto> ShowWriterPosts(int writerId);
    ShowPostDto GetById(int id);
    int GetWriterIdByPostId(int postId);
    bool Update(ShowPostDto dto);
    bool Delete(int id);
    List<ShowPostDto> GetFilteredPosts(PostFilterDto dto);

}
