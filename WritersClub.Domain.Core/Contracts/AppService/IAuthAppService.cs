using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WritersClub.Domain.Core.Dto;

namespace WritersClub.Domain.Core.Contracts.AppService
{
    public interface IAuthAppService
    {
        void Register(CreateUserDto dto);
        int Login(LoginUserDto dto);
    }
}
