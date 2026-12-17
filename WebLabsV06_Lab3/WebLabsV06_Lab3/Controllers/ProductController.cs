using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06_Lab3.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult UserProducts()
        {
            return View();
        }
    }
}