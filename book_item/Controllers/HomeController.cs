using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using book_item.Models;
using book_item.services;


namespace book_item.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly  logic _logic;

    public HomeController(ILogger<HomeController> logger , logic logic)
    {
        _logger = logger;
        _logic=logic;
    }

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index()
    {
        if(HttpContext.Session.GetString("c_username") == null)
        {
            return RedirectToAction("Login","Home");
        }
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult Login()
    {
        return View();
    }

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(vm_login user)
    {
        var result = _logic.login(user);
        if(result != null)
        {
            HttpContext.Session.SetString("c_username",result.c_username);
            HttpContext.Session.SetString("c_email",result.c_email);
            if(result.c_email == "lakhanichandresh2005@gmail.com")
            {
                return Json(new {success=true,message="Login Successfully done.",url="/Admin/Index"});
            }
            else
            {
                return Json(new {success=true,message="Login Successfully done.",url="/Home/Index"});
            }
            
        }
        else
        {
            return Json(new {success=false,message="Login Failed.",url="/Home/Index"});

        }
    }
    [HttpPost]
    public IActionResult Register(t_user user)
    {
        if (_logic.getuser(user.c_email))
        {
            return Json(new {success=false,message="Email register already.",url="/Home/Login"});
        }
        if(user.c_imagefile!=null && user.c_imagefile.Length > 0)
        {
            var filename=user.c_email+Path.GetExtension(user.c_imagefile.FileName);
            var filepath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\UserImages",filename);
            Directory.CreateDirectory(Path.GetDirectoryName(filepath));
            using(var stream=new FileStream(filepath, FileMode.Create))
            {
                user.c_imagefile.CopyTo(stream);
            }
            user.c_image=filename;
        }
        else
        {
            user.c_image="";
        }
        var result = _logic.register(user);
        if (result != false)
        {
            return Json(new {success=true,message="register Successfully done.",url="/Home/Login"});
        }
        else
        {
            return Json(new {success=false,message="register Failed.",url="/Home/Register"});
        }
    }
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login","Home");
    }
    public IActionResult Privacy()
    {
        return View();
    }

    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Getperchase()
    {
        var result = _logic.Getperchase();
         if(result != null)
        {
            return Json(new{success=true,message="Data Will come.",data=result});
        }
        else
        {
             return Json(new{success=false,message="Data Will not come.",data=result});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Addperchase(t_perchase p)
    {
        var result = _logic.Addperchase(p);
         if(result != false)
        {
            
            var i=new t_item{
                c_astock=p.c_astock-p.c_quantity,
                c_name=p.c_name
            };
            _logic.Updateitems(i);
            return Json(new{success=true,message="Perchase add conform."});
        }
        else
        {
             return Json(new{success=false,message="Perchase add conform."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
