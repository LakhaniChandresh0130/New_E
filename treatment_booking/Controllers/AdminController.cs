using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using treatment_booking.Models;
using treatment_booking.Services;

namespace treatment_booking.Controllers;

public class AdminController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly logic _logic;

    public AdminController(ILogger<HomeController> logger, logic logic  )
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

    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Gettreatment()
    {
        var result=_logic.GetTreatments();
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
    public IActionResult Addtreatment(t_treatment t)
    {
        var result =_logic.Addtreatment(t);
        
        if(result != false)
        {
            return Json(new{success=true,message="Treatmet Add Successfully."});
        }
        else
        {
            return Json(new{success=false,message="Treatmet Add Failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Edittreatment(t_treatment t)
    {
        var result=_logic.Edittreatment(t);
        if(result != false)
        {
            return Json(new{success=true,message="Treatmet Edit Successfully."});
        }
        else
        {
            return Json(new{success=false,message="Treatmet Edit Failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Deletetreatment(int c_treatmentid)
    {
        var result=_logic.Deletetreatment(c_treatmentid);
        if(result != false)
        {
            return Json(new{success=true,message="Treatmet Delete Successfully."});
        }
        else
        {
            return Json(new{success=false,message="Treatmet Delete Failed."});
        }
    }
    
}
