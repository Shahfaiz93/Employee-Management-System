using Microsoft.AspNetCore.Mvc;
namespace CRUD.Controllers
{
    public class LandingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}