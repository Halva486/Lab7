using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebLabsV06_Lab2.Models;

namespace WebLabsV06_Lab2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Text"] = "Лабораторная работа 2";

            List<ListDemo> listDemo = new List<ListDemo>
            {
                new ListDemo { ListItemValue = "1", ListItemText = "Первый элемент" },
                new ListDemo { ListItemValue = "2", ListItemText = "Второй элемент" },
                new ListDemo { ListItemValue = "3", ListItemText = "Третий элемент" }
            };

            ViewData["Lst"] = new SelectList(
                listDemo,
                "ListItemValue",
                "ListItemText"
            );

            return View();
        }
    }
}