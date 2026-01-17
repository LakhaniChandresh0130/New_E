using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop;
using MVC;

namespace MyApp.Namespace
{

    public class AdminController : Controller
    {
        private readonly UserHelper _uh;

        public AdminController(UserHelper uh)
        {
            _uh=uh;
        }

        // GET: AdminController
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public IActionResult ADDBus(t_Bus bus)
        {
            try
            {

                bool res=_uh.AddBus(bus);

                if (res)
                {
                    return Json(new{success=true,message="Operation Successfully Performed"});
                }
                else
                {
                    return Json(new{success=false,message="Bus Not Added Successfully"});
                }
                
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        [HttpGet]

        public IActionResult AllBus()
        {
            var res=_uh.AllBus();
            return  Json(res);
        }

        [HttpPost]

        public IActionResult DeleteBus(int bid)
        {
            try
            {

                bool res=_uh.DeleteBus(bid);

                if (res)
                {
                    return Json(new{success=true,message="Deleted Successfully"});
                }
                else
                {
                    return Json(new{success=false,message="Delete Not Successfully"});
                }
                
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        [HttpPost]

        public IActionResult UpdateBus(t_Bus bus)
        {
            try
            {
                bool res=_uh.UpdateBus(bus);

                if (res)
                {
                    return Json(new{success=true,message="Bus Details Updated Successfully"});
                }
                else
                {
                    return Json(new {success=false,message="Bus Details Not Updated Successfully "});
                }
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        [HttpPost]

        public IActionResult AddExpense(t_Expense expense)
        {
            try
            {
                bool res=_uh.AddExpense(expense);

                if (res)
                {
                    return Json(new{success=true,message="Expense Add Successfully"});
                }
                else
                {
                    return Json(new{success=false,message="Expense Not Added Successfully"});
                }
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        
        
        [HttpGet]
        public ActionResult GetProfitByTrip(int busid)
        {
            try
            {
                int totalIncome = _uh.totalincome(busid);
                int totalExpense = _uh.totalExpense(busid);
                int profit = totalIncome - totalExpense;

                Console.WriteLine(totalExpense);
                Console.WriteLine(totalIncome);
                Console.WriteLine(profit);

                return Json(new
                {
                    success = true,
                    busid,
                    totalIncome,
                    totalExpense,
                    profit
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]

        public IActionResult ViewAvavilableSeat(int busid)
        {
            try
            {
                int aseat=_uh.viewavailableseat(busid);

                return Json(new
                {
                    success=true,
                    aseat

                });
                
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        

    }
}
