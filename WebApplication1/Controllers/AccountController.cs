using Microsoft.AspNetCore.Mvc;
using WritersClub.Application.AppService;
using WritersClub.Domain.Core.Contracts.AppService;
using WritersClub.Domain.Core.Dto;
using WritersClub.UI.Models;

namespace WritersClub.UI.Controllers;

public class AccountController(IAuthAppService _authAppService) : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var newUser = new CreateUserDto
        {
            FullName = model.FullName,
            Username = model.Username,
            Password = model.Password
        };
        return RedirectToAction("Login");
    }
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = new LoginUserDto
        {
            Username = model.Username,
            Password = model.Password
        };
        var loginResault = _authAppService.Login(user);
        if (loginResault == 0) 
        {
            ViewBag.error = "username/password invalid";
        }
        //inja bayad userid ro ersal konim be jaei valli fellan nmidonam koja
        return RedirectToAction();//badan por she ke mikhad be kodom safhe bere
    }
}
