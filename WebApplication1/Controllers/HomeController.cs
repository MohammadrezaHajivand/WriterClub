using Microsoft.AspNetCore.Mvc;
using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Dto;
using WritersClub.UI.Models;

namespace WebApplication1.Controllers;

public class HomeController(IUserAppService _userAppService,IPostAppService _postAppService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var model = new HomePageViewModel();
        model.Posts = (_userAppService.GetAllPost()).Posts;
        return View(model);
    }
    [HttpGet]
    public IActionResult Index(string? postTitle, string? categoryTitle)
    {
        var filter = new PostFilterDto
        {
            PostTitle = postTitle,
            CategoryTitle = categoryTitle
        };

        var posts = _postAppService.GetFilteredPosts(filter);

        var model = new HomePageViewModel();
        model.Posts = (_userAppService.GetAllPost()).Posts;

        return View(model);
    }
}
