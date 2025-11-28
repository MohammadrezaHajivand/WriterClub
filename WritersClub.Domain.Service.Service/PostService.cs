using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Service.Service;

public class PostService(IPostRepository _postRepo) : IPostService
{
    public ShowPostDto GetById(int id)
    {
        return _postRepo.GetById(id);
    }

    public List<ShowPostDto> GetPostsByWriterId(int writerId)
    {
        return _postRepo.GetPostsByWriterId(writerId);
    }

    public bool Update(ShowPostDto dto)
    {
        return _postRepo.Update(dto);
    }
    public int GetWriterIdByPostId(int postId)
    {
        return _postRepo.GetWriterIdByPostId(postId);
    }

    public bool Delete(int id)
    {
        return _postRepo.DeletePost(id);
    }

    public List<ShowPostDto> GetFilteredPosts(PostFilterDto dto)
    {
        return _postRepo.GetFilteredPosts(dto);
    }
}
