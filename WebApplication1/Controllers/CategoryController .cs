using Microsoft.AspNetCore.Mvc;
using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Dto;
using WritersClub.UI.Models;

namespace WritersClub.UI.Controllers;

public class CategoryController : Controller
{
    private readonly ICategoryAppService _categoryAppService;

    public CategoryController(ICategoryAppService categoryAppService)
    {
        _categoryAppService = categoryAppService;
    }
    [HttpGet]
    public IActionResult Create(int ownerId)
    {
        var vm = new CreateCategoryViewModel
        {
            OwnerId = ownerId
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult Create(CreateCategoryViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var dto = new CategoryDto
        {
            Title = vm.Title,
            OwnerId = vm.OwnerId
        };

        var success = _categoryAppService.Create(dto);
        if (!success) return BadRequest();

        return RedirectToAction("Index", "Writer", new { id = vm.OwnerId });
    }


    [HttpPost]
    public IActionResult Delete(int id)
    {
        var result = _categoryAppService.Delete(id);
        if (!result) return NotFound();

        return RedirectToAction("Index", "Writer");
    }
}


