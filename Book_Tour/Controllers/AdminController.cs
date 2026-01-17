using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Book_Tour.Models;
using Book_Tour.Services;

namespace Book_Tour.Controllers;

public class AdminController : Controller
{
    private readonly logic _logic;
    public AdminController(logic logic)
    {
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
    public IActionResult Gettrips()
    {
        var trips = _logic.getalltrip();
        return 
        Json(new {success=true, data=trips});
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Addtrip(t_bus bus)
    {
        var result = _logic.addtrip(bus);
        if(result == true)
        {
            return Json(new {success=true,message="Trip added successfully."});
        }
        return Json(new {success=false,message="Failed to add trip."});
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Deletetrip(int c_id)
    {
        var result = _logic.deletetrip(c_id);
        if(result == true)
        {
            return Json(new {success=true,message="Trip deleted successfully."});
        }
        return Json(new {success=false,message="Failed to delete trip."});
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Updatetrip(t_bus bus)
    {
        var result = _logic.updatetrip(bus);
        if(result == true)
        {
            return Json(new {success=true,message="Trip updated successfully."});
        }
        return Json(new {success=false,message="Failed to update trip."});
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    [HttpPost]
    public IActionResult AddExpense(t_expense expense)
    {
        var result = _logic.addexpense(expense);
        if(result == true)
        {
            return Json(new {success=true,message="Expense added successfully."});
        }
        return Json(new {success=false,message="Failed to add expense."});
    }
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[HttpGet]
public IActionResult GetExpenses(int c_id)
{
    var expenses = _logic.getexpense(c_id);
    return Json(new {success=true, data=expenses});

}

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[HttpGet]
public IActionResult GetAvailableSeats(int c_id)
{
    var expenses = _logic.getseat(c_id);
    return Json(new {success=true, data=expenses});
    
}
}