using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Employee_leave.Models;
using Employee_leave.Services;

namespace Employee_leave.Controllers;

public class AdminController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly logic _logic;

    public AdminController(ILogger<HomeController> logger,logic logic)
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
    public IActionResult Addemploye(t_employ e)
    {
        e.c_hsalary=e.c_salary/208;
        var result =_logic.Addemploy(e);
        if(result != false)
        {
                return Json(new {success = true,message="Add Successfully Done."});
        }
        else
        {
            return Json(new {success = false,message="Add employee Failed."});

        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
     [HttpPost]
    public IActionResult Updateemploye(t_employ e)
    {
        e.c_hsalary=e.c_salary/208;
        var result =_logic.Updatemploy(e);
        if(result != false)
        {
                return Json(new {success = true,message="Update Successfully Done."});
        }
        else
        {
            return Json(new {success = false,message="Update employee Failed."});

        }
    }

     [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[HttpPost]
public IActionResult Delete(int c_userid)
    {
        
        var result=_logic.Deleteemploy(c_userid);
        if(result != false)
        {
            return Json(new{success=true,message="Delete Employe Successfully Done."});
        }
        else
        {
            return Json(new{success=false,message="Delete Employee Failed."});
        }

    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult GetUsers()
    {
        var result=_logic.Getemploye();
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

    public IActionResult Getstatistic(string c_username)
    {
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
     [HttpPost]
    public IActionResult Add(t_extra e)
    {
        var result =_logic.Addextrawork(e);
        if(result != false)
        {
                return Json(new {success = true,message="Add Successfully Done."});
        }
        else
        {
            return Json(new {success = false,message="Add Failed."});

        }
    }
}
