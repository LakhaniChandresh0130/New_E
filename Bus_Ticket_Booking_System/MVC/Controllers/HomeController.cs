using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly UserHelper _uh;

    public HomeController(ILogger<HomeController> logger,UserHelper uh)
    {
        _logger = logger;
        _uh=uh;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    [HttpGet]

    public IActionResult Register()
    {
        return  View();
    }

    [HttpPost]

    public IActionResult Register(t_User user)
    {
        try
        {
            bool res=_uh.Register(user);

            if (res)
            {
                return Json(new{success=true,message="User Register Successfully"});
            }
            else
            {
                return Json(new{success=false,message="User Not  Register Successfully"});
            }
        }
        catch(Exception e)
        {
            return Json(new{success=false,message=e.Message});
        }
    }

    [HttpGet]

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]

    public IActionResult Login(string Email,string Password)
    {
        try
        {
            var res=_uh.Login(Email,Password);

            if (res != null)
            {
                HttpContext.Session.SetInt32("CustomerId",res.CustomerId);
                string url="";
                if (res.CustomerId == 1)
                {
                    url=Url.Action("Index","Admin");
                }
                else
                {
                     url=Url.Action("Index","User");
                }

                return Json(new{success=true,message="User Login Successfully",redirectUrl=url});
            }
            else
            {
                return Json(new{success=false,message="Invalid Email Or Password"});
            }
            
        }
        catch(Exception e)
        {
            return Json(new{success=false,message=e.Message});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
