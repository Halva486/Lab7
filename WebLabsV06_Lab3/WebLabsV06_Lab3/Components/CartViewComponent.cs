using Microsoft.AspNetCore.Mvc;

namespace WebLabsV06_Lab3.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}