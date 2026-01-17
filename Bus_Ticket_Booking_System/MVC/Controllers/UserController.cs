using Microsoft.AspNetCore.Mvc;
using MVC;

namespace MyApp.Namespace
{
    public class UserController : Controller
    {

        private readonly UserHelper _uh;
        public UserController(UserHelper uh)
        {
            
            _uh=uh;
        }

        // GET: UserController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]

        public IActionResult AllBus()
        {
            var res=_uh.AllBus();
            return Json(res);
        }

        [HttpPost]

        public IActionResult AddBook(t_Booking book)
        {
            int CustomerId= (int)HttpContext.Session.GetInt32("CustomerId");

            book.CustomerId=CustomerId;

            try
            {
                bool res=_uh.AddBook(book);

                if (res)
                {
                    return Json(new{success=true,message="Booking Successfully"});
                }
                else
                {
                    return Json(new{success=false,message="Seat Not Booked"});
                }
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        [HttpGet]

        public IActionResult AllBooking()
        {
            int CustomerId= (int)HttpContext.Session.GetInt32("CustomerId");

            var res=_uh.AllMyBook(CustomerId);
            return Json(res);
        }

        [HttpPost]

        public IActionResult UpdateStatus(int BookingId)
        {
            try
            {
                bool res=_uh.UpdateSt(BookingId);
                Console.WriteLine(BookingId);
                Console.WriteLine(res);

                if (res)
                {
                    return Json(new{success=true,message="Seat cancel Successfully"});
                }
                else
                {
                    return Json(new{success=false,message="Seat Not Successfully Cancel"});
                }
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

    }
}
