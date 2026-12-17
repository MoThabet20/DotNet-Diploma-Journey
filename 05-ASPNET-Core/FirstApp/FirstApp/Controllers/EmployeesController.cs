using Microsoft.AspNetCore.Mvc;
using FirstApp.Models;

namespace FirstApp.Controllers
{
    public class EmployeesController : Controller
    {
        List<Employees> EmployeesList;
        void CreateEmployeesModel()
        {
            //create List
            EmployeesList = new List<Employees>();
            //send data using model
            Employees model = new Employees();
            model.Name = "Ahmed";
            model.JobTittle = "CEO & Founder";
            model.Email = "Example@example.com";
            model.Description = "Lorem ipsum dolor, sit amet consectetur " +
                "adipisicing elit. Alias nostrum quae omnis perspiciatis? Ratione, inventore.";
            model.ImageName = "/profile.jpeg";
            EmployeesList.Add(model);
            
            //send data using model
             model = new Employees();
            model.Name = "Mohamed";
            model.JobTittle = "Software Engineer";
            model.Email = "Mohamed@example.com";
            model.Description = "Hello world";
            model.ImageName = "/Friends.png";
            EmployeesList.Add(model);
            
            //send data using model
            model = new Employees();
            model.Name = "Mostafa";
            model.JobTittle = "Tech Lead";
            model.Email = "Mostafa@example.com";
            model.Description = "He treats his team kindly";
            model.ImageName = "/Child.jpg";
            EmployeesList.Add(model);

            model = new Employees();
            model.Name = "Ramy";
            model.JobTittle = "Junior developer";
            model.Email = "Example@example.com";
            model.Description = "Lorem ipsum dolor, sit amet consectetur " +
                "adipisicing elit. Alias nostrum quae omnis perspiciatis? Ratione, inventore.";
            model.ImageName = "/profile.jpeg";
            EmployeesList.Add(model);

        }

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

            CreateEmployeesModel();
            ViewBag.lstEmployees = EmployeesList;
            return View(EmployeesList);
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
