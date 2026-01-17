using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using treatment_booking.Models;
using treatment_booking.Services;

namespace treatment_booking.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly logic _logic;

    public HomeController(ILogger<HomeController> logger, logic logic  )
    {
        _logger = logger;
        _logic = logic;
    }

    public IActionResult Index()
    {
        if(HttpContext.Session.GetString("c_email") == null)
        {
            return RedirectToAction("Login", "Home");
        }
        return View();
    }

    public IActionResult Privacy()
    {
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
        var loggedInUser=_logic.Login(user);
        Console.WriteLine(loggedInUser);
        if(loggedInUser!=null)
        {
            HttpContext.Session.SetString("c_email",loggedInUser.c_email);
            HttpContext.Session.SetString("c_username",loggedInUser.c_username);
            if(user.c_email=="lakhanichandresh2005@gmail.com")
            {
                return Json(new {success=true,message="Login successfully.",url="/Admin/index"});
            }
            else{
                return Json(new {success=true,message="Login successfully.",url="/Home/index"});
            }
        }
        else
        {
            return Json(new {success=false,message="Invalid email or password."});
        }
    }

    [HttpPost]
    public IActionResult Register(t_user user)
    {
        if(_logic.getuser(user.c_email))
        {
            return Json(new {success=false,message="Email already registered."});
        }
        if(user.c_imagefile!=null && user.c_imagefile.Length>0)
        {
            var fileName=user.c_email+Path.GetExtension(user.c_imagefile.FileName);
            var filePath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot//UserImages",fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            using(var stream=new FileStream(filePath,FileMode.Create))
            {
                user.c_imagefile.CopyTo(stream);
            }
            user.c_image=fileName;
        }
        else
        {
            user.c_image="";
        }
        bool isRegistered=_logic.Register(user);
        if(isRegistered)
        {
            return Json(new {success=true,message="Registration successful.",url="/Home/Login"});
        }
        else
        {
            return Json(new {success=false,message="Registration failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Home");
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Getbooking()
    {
        var result=_logic.Getbooking();
        if(result != null)
        {
            return Json(new{success=true,message="data complate.",data=result});
        }
        else
        {
            return Json(new{success=false,message="data dont come.",data=result});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Addbooking(t_treatment_booking t)
    {
        t.c_username=HttpContext.Session.GetString("c_username");
        t.c_totalamount=t.c_mindays*t.c_chargeperday;
        var result =_logic.Addbooking(t);
        if(result != false)
        {
            return Json(new{success=true,message="Treatmet Addbooking Add Successfully."});
        }
        else
        {
            return Json(new{success=false,message="Treatmet Addbooking Add Failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Editbooking(t_treatment_booking t)
    {
        t.c_username=HttpContext.Session.GetString("c_username");
        // t.c_totalamount=t.c_mindays*t.c_chargeperday;
        // Console.WriteLine(t.c_totalamount);
        var result=_logic.Editbooking(t);
        if(result != false)
        {
            return Json(new{success=true,message="Treatmet booking Edit Successfully."});
        }
        else
        {
            return Json(new{success=false,message="Treatmet booking Edit Failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Deletebooking(int c_bookingid)
    {
        var result=_logic.Deletebooking(c_bookingid);
        if(result != false)
        {
            return Json(new{success=true,message="Treatmet booking Delete Successfully."});
        }
        else
        {
            return Json(new{success=false,message="Treatmet Delete booking Failed."});
        }
    }
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
