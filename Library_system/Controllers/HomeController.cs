using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Library_system.Models;
using Library_system.services;

namespace Library_system.Controllers;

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
        if (HttpContext.Session.GetString("c_username") == null)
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Login(vm_login user)
    {
        var result=_logic.login(user);
        if(result != null)
        {
            HttpContext.Session.SetString("c_username",result.c_username);
            HttpContext.Session.SetString("c_email",result.c_email);
            if(user.c_email == "lakhanichandresh2005@gmail.com")
            {
                return Json(new {success=true,message="Login Successfully Done.",url="/Admin/Index"});
            }
            else
            {
                return Json(new {success=true,message="Login Successfully Done.",url="/Home/Index"});
            }
        }
        else
        {
            return Json(new {success=false,message="Login not Successfully Done.",url="/Home/Login"});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Register(t_user user)
    {if (!ModelState.IsValid)
    {
        var errors = ModelState
            .Where(x => x.Value.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Errors.First().ErrorMessage
            );

        return Json(new { success = false, errors });
    }
        if (_logic.getuser(user.c_email))
        {
            return Json(new{success=false,message="Email Already Register.",url="/Home/Login"});
        }
        if(user.c_imagefile != null && user.c_imagefile.Length > 0)
        {
            var filename=user.c_email+Path.GetExtension(user.c_imagefile.FileName);
            var filepath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\UserImages",filename);
            Directory.CreateDirectory(Path.GetDirectoryName(filepath));
            using (var stream=new FileStream(filepath, FileMode.Create))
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
            
            return Json(new {success=true,message="Register Successfully Done.",url="/Home/Login"});
        }
        else
        {
            return Json(new {success=false,message="Register not Successfully Done.",url="/Home/Register"});
        }
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login","Home");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[HttpPost]
public IActionResult Add(t_book b)
    {
        if(_logic.havebook(b.c_dname,b.c_ftimeslot,b.c_ttimeslot) != 0)
        {
            return Json(new{success=false,message="Appointment Already Booked."});
        }
        b.c_name=HttpContext.Session.GetString("c_username");
        var result=_logic.addbook(b);
        if(result != false)
        {
            return Json(new{success=true,message="Add Opration Done."});
        }
        else
        {
            return Json(new{success=false,message="Add Opration Not Done."});
        }
    }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[HttpPost]
public IActionResult Update(t_book b)
    {
        if(_logic.havebookforupdate(b.c_bid,b.c_dname,b.c_ftimeslot,b.c_ttimeslot) != 0)
        {
            return Json(new{success=false,message="Appointment Already Booked."});
        }
        b.c_name=HttpContext.Session.GetString("c_username");
        var result=_logic.updatebook(b);
        if(result != false)
        {
            return Json(new{success=true,message="Update Opration Done."});
        }
        else
        {
            return Json(new{success=false,message="Update Opration Not Done."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Get()
    {
        var  result=_logic.getbook();
        if(result != null)
        {
            return Json(new{success=true,message="Data Get successfully.",data=result});
        }
        else
        {
            return Json(new{success=false,message="Data Not Get successfully.",data=result});
        }
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Profile()
    {
        var c_email=HttpContext.Session.GetString("c_email");
        Console.WriteLine(c_email);
        var result=_logic.getuserprofile(c_email);
        if(result != null)
        {
            return Json(new{success=true,message="Data Get Opration Done.",data=result});
        }
        else
        {
            return Json(new{success=false,message="Data Get Opration Not Done.",data=result});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult UpdateProfile()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[HttpPost]
public IActionResult UpdateProfile(t_user u)
    {
        
        if(u.c_imagefile != null && u.c_imagefile.Length > 0)
        {
            var filename=u.c_email+Path.GetExtension(u.c_imagefile.FileName);
            var filepath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\UserImages",filename);
            Directory.CreateDirectory(Path.GetDirectoryName(filepath));
            using (var stream=new FileStream(filepath, FileMode.Create))
            {
                u.c_imagefile.CopyTo(stream);
            }
            u.c_image=filename;
        }
        else
        {
            u.c_image="";
        }
        var result=_logic.updateprofile(u);
        if(result != false)
        {
            return Json(new{success=true,message="Update Opration Done."});
        }
        else
        {
            return Json(new{success=false,message="Update Opration Not Done."});
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
