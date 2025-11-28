

using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Core.Contracts.Repository
{
    public interface IUserRepository
    {
        List<Post> GetAllPost();
    }
}
