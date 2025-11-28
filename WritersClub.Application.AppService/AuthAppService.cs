using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Application.AppService
{
    public class AuthAppService(IAuthService _authService) : IAuthAppService
    {

        public void Register(CreateUserDto dto)
        {
            var newuser = new User
            {
                FullName = dto.FullName,
                Username = dto.Username,
                Password = dto.Password,
            };
            _authService.CreateUser(newuser);
        }
        public int Login(LoginUserDto dto)
        {
            var loginResault = _authService.Login(dto.Username, dto.Password);
            if (loginResault==0)return 0;
            return loginResault;
        }

    }
}
