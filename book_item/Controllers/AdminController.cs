using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using book_item.Models;
using book_item.services;


namespace book_item.Controllers;

public class AdminController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly  logic _logic;

    public AdminController(ILogger<HomeController> logger , logic logic)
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
public IActionResult Getitem()
    {
        var result=_logic.getitem();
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
    [HttpPost]
    public IActionResult Additem(t_item i)
    {
        
        if(i.c_imagefile!=null && i.c_imagefile.Length > 0)
        {
            var filename=i.c_name+Path.GetExtension(i.c_imagefile.FileName);
            var filepath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\ItemImages",filename);
            Directory.CreateDirectory(Path.GetDirectoryName(filepath));
            using(var stream=new FileStream(filepath, FileMode.Create))
            {
                i.c_imagefile.CopyTo(stream);
            }
            i.c_image=filename;
        }
        else
        {
            i.c_image="";
        }
        var result = _logic.Additem(i);
        if (result != false)
        {
            return Json(new {success=true,message="Add item Successfully done."});
        }
        else
        {
            return Json(new {success=false,message="Add item Failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Updateitem(t_item item)
    {
        if(item.c_imagefile!=null && item.c_imagefile.Length > 0)
        {
            var filename=item.c_name+Path.GetExtension(item.c_imagefile.FileName);
            var filepath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\ItemImages",filename);
            Directory.CreateDirectory(Path.GetDirectoryName(filepath));
            using(var stream=new FileStream(filepath, FileMode.Create))
            {
                item.c_imagefile.CopyTo(stream);
            }
            item.c_image=filename;
        }
        else
        {
            item.c_image="";
        }
        var result = _logic.Updateitem(item);
        if (result != false)
        {
            return Json(new {success=true,message="Update item Successfully done."});
        }
        else
        {
            return Json(new {success=false,message="Update item Failed."});
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [HttpPost]
    public IActionResult Deleteitem(int c_itemid)
    {
        var result=_logic.Deleteitem(c_itemid);
        if (result != false)
        {
            return Json(new {success=true,message="Delete item Successfully done."});
        }
        else
        {
            return Json(new {success=false,message="Delete item Failed."});
        }
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
