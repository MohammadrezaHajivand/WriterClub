
using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Contracts.Service;
using WritersClub.Domain.Core.Dto;
using WritersClub.Domain.Core.Entities;

namespace WritersClub.Application.AppService
{
    public class UserAppService(IUserService _userService) : IUserAppService
    {
        public GetAllPostsDto GetAllPost()
        {
            var posts = _userService.GetAllPost();
            return new GetAllPostsDto { Posts = posts };
        }


    }
}
