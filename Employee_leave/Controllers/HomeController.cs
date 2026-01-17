using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Employee_leave.Models;
using Employee_leave.Services;

namespace Employee_leave.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly logic _logic;

    public HomeController(ILogger<HomeController> logger,logic logic)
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
     [HttpPost]
    public IActionResult Login(vm_login user)
    {
        var result =_logic.login(user);
        if(result != null)
        {
            HttpContext.Session.SetString("c_username",result.c_username);
            HttpContext.Session.SetString("c_email",result.c_email);
            if(user.c_email == "lakhanichandresh2005@gmail.com")
            {
                return Json(new {success = true,message="Login Successfully Done.",url="/Admin/Index"});
            }
            else
            {
                return Json(new {success = true,message="Login Successfully Done.",url="/Home/Index"});

            }
        }
        else
        {
            return Json(new {success = false,message="Login Failed.",url="/Home/Login"});

        }
    }

     [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[HttpPost]
public IActionResult Register(t_user user)
    {
        Console.WriteLine(user.c_email + user.c_city+user.c_state+user.c_dob+user.c_imagefile+user.c_password+user.c_username);
        if (_logic.getuser(user.c_email))
        {
            return Json(new{success=false,message="Email Already Registered."});
        }
        if(user.c_imagefile!=null && user.c_imagefile.Length > 0)
        {
            var filename=user.c_email+Path.GetExtension(user.c_imagefile.FileName);
            var filepath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\UserImages",filename);
            Directory.CreateDirectory(Path.GetDirectoryName(filepath));
            using(var stream = new FileStream(filepath, FileMode.Create))
            {
                user.c_imagefile.CopyTo(stream);
            }
            user.c_image=filename;
        }
        else
        {
            user.c_image="";
        }
        var result=_logic.register(user);
        if(result != false)
        {
            return Json(new{success=true,message="Register Successfully Done.",url="/Home/Login"});
        }
        else
        {
            return Json(new{success=false,message="Register Failed.",url="/Home/Register"});
        }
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
    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login","Home");
    }

     [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
     [HttpPost]
     public IActionResult Addleave(t_leave leave)
    {
        leave.c_username=HttpContext.Session.GetString("c_username");
        var result=_logic.Addleave(leave);
        if(result != false)
        {
            return Json(new{success=true,messgage="Add Leave successfully."});
        }
        else
        {
            return Json(new{success=false,messgage="Add Leave Failed with Logic."});
        }
    }
     [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
     public IActionResult Getleave()
    {
        var result = _logic.Getleave();
        if(result != null)
        {
            return Json(new{success=true,messgage="Date get Done.",data=result});
        }
        else
        {
            return Json(new{success=false,messgage="Date not get.",data=result});

        }
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Getstatistic()
    {
        var c_username =Convert.ToString(HttpContext.Session.GetString("c_username"));
        var result=_logic.getstate(c_username);
        if(result != null)
        {
            return Json(new {success=true,data=result,messaage="Data Will Get."});
        }
        else
        {
             return Json(new {success=false,data=result,messaage="Data Will not Get."});
        }
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
