
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using WebLabsV06_Lab2.Controllers;
using WebLabsV06_Lab3.Controllers;
using Xunit;

namespace WebLabsV06_Lab3.Tests
{
    public class ControllerTests
    {
   

        [Fact]
        public void Product_Index_ReturnsView()
        {
            var controller = new ProductController();

            var result = controller.Index();

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void Product_UserProducts_ReturnsView()
        {
            var controller = new ProductController();

            var result = controller.UserProducts();

            Assert.IsType<ViewResult>(result);
        }

       

        [Fact]
        public void Admin_Index_ReturnsView()
        {
            var controller = new AdminController();

            var result = controller.Index();

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void Admin_RequiresAdminRole()
        {
            var attribute = typeof(AdminController)
                .GetCustomAttribute<AuthorizeAttribute>();

            Assert.NotNull(attribute);
            Assert.Equal("admin", attribute!.Roles);
        }

     

        [Fact]
        public void Home_Index_ReturnsView()
        {
            var controller = new HomeController();

            var result = controller.Index();

            Assert.IsType<ViewResult>(result);
        }
    }
}
