using WritersClub.Domain.Core.Contracts.Repository;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Service.Service
{
    public class AuthService(IAuthRepository _authRepo) : IAuthService
    {
        public void CreateUser(User newuser)
        {
            _authRepo.CreateUser(newuser);
        }

        public int Login(string username, string password)
        {
            var user = _authRepo.GetByUsername(username);
            if (user == null) return 0;
            if (user != null && user.Password == password) return user.Id;
            return 0;
        }
    }
}
