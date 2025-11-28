using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Domain.Core.Contracts.AppService
{
    public interface IUserAppService
    {
        GetAllPostsDto GetAllPost();
    }
}
