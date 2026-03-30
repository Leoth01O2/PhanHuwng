using LeothWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LeothWeb.Controllers
{
    public class HomeController : Controller
    {
        public HomeController()
        {
        }

        public IActionResult Index()
        {

            return View();
        }
    }
}