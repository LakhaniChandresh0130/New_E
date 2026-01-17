using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Book_Tour.Models;
using Book_Tour.Services;

namespace Book_Tour.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly logic _logic;

    public HomeController(ILogger<HomeController> logger, logic logic)
    {
        _logger = logger;
        _logic = logic;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index()
    {
        if(HttpContext.Session.GetString("c_email") == null)
        {
            return RedirectToAction("Login", "Home");
        }
        return View();
    }

    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Privacy()
    {
        if(HttpContext.Session.GetString("c_email") != null)
        {
            return RedirectToAction("Login", "Home");
        }
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(vm_login user)
    {
        var loggedInUser = _logic.Login(user);
        if (loggedInUser != null)
        {
            HttpContext.Session.SetString("c_email", loggedInUser.c_email);
            HttpContext.Session.SetString("c_username", loggedInUser.c_username);
            if(user.c_email == "lakhanichandresh2005@gmail.com")
            {
                return Json(new {success=true,message="Login successfully.",url="/Admin/index"});
            }
            return Json(new {success=true,message="Login successfully.",url="/Home/index"});
        }
        return Json(new {success=false,message="Login failed."});
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(t_user user)
    {
        if (_logic.getuser(user.c_email))
        {
            return Json(new {success=false,message="Email already Register.",url="/Home/Login"});
        }


        if(user.c_imagefile!=null && user.c_imagefile.Length > 0)
        {
            var fileName=user.c_email+ Path.GetExtension(user.c_imagefile.FileName);
            var filePath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\UserImages",fileName);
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

        var result=_logic.Register(user);
        if(result == true)
        {
            return Json(new {success=true,message="Register successfully.",url="/Home/Login"});
        }
        else
        {
            return Json(new {success=false,message="Register failed."});
        }


    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public  IActionResult Getbookings()
    {
        var bookings = _logic.getbookings();
        return 
        Json(new {success=true, data=bookings});
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult AddBooking(t_booking booking)
    {
        var result = _logic.addbooking(booking);
        if(result == true)
        {
            return Json(new {success=true,message="Booking added successfully."});
        }
        else
        {
            return Json(new {success=false,message="Booking addition failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult DeleteBooking(int c_id)
    {
        var result = _logic.deletebooking(c_id);
        if(result == true)
        {
            return Json(new {success=true,message="Booking deleted successfully."});
        }
        else
        {
            return Json(new {success=false,message="Booking deletion failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult UpdateBooking(t_booking booking)
    {
        var result = _logic.updatebooking(booking);
        if(result == true)
        {
            return Json(new {success=true,message="Booking updated successfully."});
        }
        else
        {
            return Json(new {success=false,message="Booking updation failed."});
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Home");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
