using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Core.Contracts.Repository
{
    public interface IAuthRepository
    {
        void CreateUser(User newuser);
        User GetByUsername(string username);



    }
}
