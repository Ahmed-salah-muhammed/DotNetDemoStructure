using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace ITISystem.Controllers
{
    public class StateController : Controller
    {
        public StateController()
        {
            
        }

        public IActionResult setSession(string name, int age)
        {
            HttpContext.Session.SetString("Name", name);
            HttpContext.Session.SetInt32("Age", age);
            return Content("session stored successfully");
        }

        public IActionResult getSession()
        {
            string n = HttpContext.Session.GetString("Name");
            int? a = HttpContext.Session.GetInt32("Age");
            return Content($"Name is {n} and the age is {a}");
        }

    }
}
