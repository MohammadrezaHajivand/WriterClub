using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Service.Service
{
    public class UserService(IUserRepository _userRepo) : IUserService
    {
        public List<Post> GetAllPost()
        {
            return _userRepo.GetAllPost();
        }
    }
}
