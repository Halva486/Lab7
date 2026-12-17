
using Microsoft.AspNetCore.Mvc;
using WebLabsV06_Lab3.Models;
using System.Collections.Generic;

namespace WebLabsV06_Lab3.Components
{
    public class MenuViewComponent : ViewComponent
    {
        private List<MenuItem> _menuItems = new List<MenuItem>
        {
            new MenuItem
            {
                Controller = "Home",
                Action = "Index",
                Text = "Лб 2"
            },

            new MenuItem
            {
                Controller = "Product",
                Action = "Index",
                Text = "Каталог"
            },

            new MenuItem
            {
                Controller = "Admin",
                Action = "Index",
                Text = "Администрирование"
            }
        };

        public IViewComponentResult Invoke()
        {
            var user = HttpContext.User;

            bool isAdmin =
                user.Identity?.IsAuthenticated == true &&
                user.IsInRole("admin");

            if (!isAdmin)
            {
                _menuItems.RemoveAll(
                    item => item.Controller == "Admin");
            }

            var controller =
                ViewContext.RouteData.Values["controller"];

            var page =
                ViewContext.RouteData.Values["page"];

            var area =
                ViewContext.RouteData.Values["area"];

            foreach (var item in _menuItems)
            {
                var matchController =
                    controller?.Equals(item.Controller) ?? false;

                var matchArea =
                    area?.Equals(item.Area) ?? false;

                if (matchController || matchArea)
                {
                    item.Active = "active";
                }
            }

            return View(_menuItems);
        }
    }
}
