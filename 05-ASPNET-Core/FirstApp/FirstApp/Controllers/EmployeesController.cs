using Microsoft.AspNetCore.Mvc;
using FirstApp.Models;

namespace FirstApp.Controllers
{
    public class EmployeesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult List()
        {
            //to send a dynamic data to view
            //it accept ant type of data
            ViewBag.Department = "Sales";

            //can send data in ViewData
            ViewData["Salary"] = 5000;

            //send data using model
            string data = "Ahmed";
            return View("List",data);
        }

        public IActionResult Details()
        {
            //i can receive data from view 
            //important Note: during navegtion between actions ---> the value of
            //   ViewBag,ViewData[] become zero (default value)
            decimal Salary = Convert.ToDecimal(ViewData["Salary"]);


            return View();
        }
    }
}
