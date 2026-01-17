using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Library_system.Models;
using Library_system.services;

namespace Library_system.Controllers;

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
        if (HttpContext.Session.GetString("c_username") == null)
        {
            return RedirectToAction("Login","Home");
        }
        return View();
    }

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Get()
    {
        var  result=_logic.getdoctor();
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
    [HttpPost]
    public IActionResult Add(t_doctor d)
    {
        var  result=_logic.adddoctor(d);
        if(result != null)
        {
            return Json(new{success=true,message="Add Doctor Get successfully."});
        }
        else
        {
            return Json(new{success=false,message="Add Doctor Not Get successfully."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Update(t_doctor d)
    {
        var  result=_logic.updatedoctor(d);
        if(result != null)
        {
            return Json(new{success=true,message="Update Doctor Get successfully."});
        }
        else
        {
            return Json(new{success=false,message="Update Doctor Not Get successfully."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Delete(int c_did)
    {
        var  result=_logic.deletedoctor(c_did);
        if(result != null)
        {
            return Json(new{success=true,message="Delete Doctor Get successfully."});
        }
        else
        {
            return Json(new{success=false,message="Delete Doctor Not Get successfully."});
        }
    }

}
