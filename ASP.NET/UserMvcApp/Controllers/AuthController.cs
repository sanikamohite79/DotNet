using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;
using UserMvcApp.Models.Users;

using UserMvcApp.Services;

namespace PortalApp.Controllers;

public class AuthController : Controller
{
    private IUserService Userservice;

    public AuthController( IUserService Userservice)
    {
        this.Userservice = Userservice;
    }
    //Action Methods

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel login, CancellationToken cancellationToken)
    {
        var users = await Userservice.GetAllUsersAsync(new User { Username = login.Username });
        var status = users?.FirstOrDefault(user => user.Username == login.Username);

        if (status == null || login.Password != status.Password)
        {
            ViewBag.Message = "Invalid username or password";
            return View(login);
        }
            
        return RedirectToAction("Index", "Dashboard");
    }


    [HttpGet]
    public async Task<IActionResult> UserRegister()
    {
        return View();
    }


[HttpPost]
public async Task<IActionResult> UserRegister(User model)
{
    bool status = await Userservice.AddUserAsync(model);

    if (status)
    {
        return RedirectToAction("Index", "Dashboard");
    }

    ViewBag.Message = "Failed to register user.";
    return View(model);
}
public IActionResult Logout()
    {
        return this.RedirectToAction("Login");
    }

}
