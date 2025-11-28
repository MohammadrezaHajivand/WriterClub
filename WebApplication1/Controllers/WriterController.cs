using Microsoft.AspNetCore.Mvc;
using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.UI.Models;

namespace WritersClub.UI.Controllers;

public class WriterController(IPostAppService _postAppService,ICategoryAppService _categoryAppService) : Controller
{
    public IActionResult Index(int id)
    {
        var posts = _postAppService.ShowWriterPosts(id);
        var categories = _categoryAppService.GetWriterCategories(id);
        var model = new WriterViewModel
        {
            Posts = posts,
            Categories =categories
        };
        return View(model);
    }
}
