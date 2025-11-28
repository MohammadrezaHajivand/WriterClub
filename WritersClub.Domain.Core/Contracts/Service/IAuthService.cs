using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Core.Contracts.Service
{
    public interface IAuthService
    {
        void CreateUser(User newuser);
        int Login(string username, string password);
    }
}
