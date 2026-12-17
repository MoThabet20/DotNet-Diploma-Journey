using Microsoft.AspNetCore.Mvc;

namespace FirstApp.Controllers
{
    public class HomeController : Controller
    {
        //IActionResult : its represent to view return
        //i can change the return type to any type like int 
        
        //firstView
        public IActionResult Index() 
        {
            return View();

            //can send another view as a string parameter to View
            //return View("Create");

            //can execute a view in different view folder by its path
            //  ----> in few cases according to business requirments
            //return View("/CustomView/Index.cshtml");
        }

        //secondView
        public IActionResult Create()
        {
            ///return View();
            return RedirectToAction("Login");
        }

        //ThirdView
        public int Login()
        {
           
            return 10;
        }
    }
}
