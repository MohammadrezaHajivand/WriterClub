using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Application.AppService;

public class PostAppService(IPostService _postService) : IPostAppService
{
    public ShowPostDto ShowPostById(int id)
    {
        var post = _postService.GetById(id);
        if (post == null) return null!;
        return post;
    }

    public List<ShowPostDto> ShowWriterPosts(int writerId)
    {
        var posts = _postService.GetPostsByWriterId(writerId);
        if (posts == null) return null!;
        return posts;
    }
    public ShowPostDto GetById(int id)
    {
        return _postService.GetById(id);
    }

    public bool Update(ShowPostDto dto) => _postService.Update(dto);

    public int GetWriterIdByPostId(int postId)
    {
        return _postService.GetWriterIdByPostId(postId);
    }

    public bool Delete(int id)
    {
        return _postService.Delete(id);
    }

    public List<ShowPostDto> GetFilteredPosts(PostFilterDto dto)
    {
        return _postService.GetFilteredPosts(dto);
    }
}
