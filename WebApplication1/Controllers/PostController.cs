using Microsoft.AspNetCore.Mvc;
using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Dto;
using WritersClub.UI.Models;

namespace WritersClub.UI.Controllers;

public class PostController(IPostAppService _postAppService, ICategoryAppService _categoryAppService,ICommentAppService _commentAppService) : Controller
{
    public IActionResult Details(int id)
    {
        var dto = _postAppService.ShowPostById(id);
        if (dto == null) return NotFound();
        var model = new ShowAllPostsViewModel()
        {
            Title = dto.Title,
            Description = dto.Description,
            ImagePath = dto.ImagePath,
            CreatedAt = dto.CreatedAt,
            Writer = dto.Writer,
            Category = dto.Category,
        };
        return View(model);
    }


    [HttpPost]
    public IActionResult AddComment(int postId, string userName, string text)
    {
        var commentDto = new CommentDto
        {
            UserName = userName,
            Text = text,
            CreatedAt = DateTime.Now
        };

        _commentAppService.AddComment(postId, commentDto);

        return RedirectToAction("Details", new { id = postId });
    }





    public IActionResult Edit(int id)
    {
        var dto = _postAppService.GetById(id);
        if (dto == null) return NotFound();
        //var writerId = _postAppService.GetWriterIdByPostId(id);
        var categories = _categoryAppService.GetWriterCategories(dto.WriterId);

        var vm = new EditPostViewModel
        {
            Post = dto,
            Categories = categories
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult Edit(ShowPostDto dto)
    {
        if (!ModelState.IsValid)//inja bayad refactor beshe chon assan model state kar nmikone chon dto pas dade shode be actio Edit
        {
            //var writerId = _postAppService.GetWriterIdByPostId(dto.Id);
            var categories = _categoryAppService.GetWriterCategories(dto.WriterId);

            var vm = new EditPostViewModel
            {
                Post = dto,
                Categories = categories
            };
            return View(vm);
        }
        var ok = _postAppService.Update(dto);
        if (!ok) return NotFound();
        return RedirectToAction("Index", "Writer");
    }
    [HttpPost]
    public IActionResult DeletePost(int id)
    {
        var deleteStatus = _postAppService.Delete(id);
        if (!deleteStatus) return NotFound();
        return RedirectToAction("index","writer");
    }
}
