using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WebAppParcijalniIspit6.Controllers;

namespace WebAppParcijalniIspit6.TestProject
{
    public class HomeControllerTests
    {
        [Fact]
        public void CheckCountValue_PassesBigNumberAndReturnsView()
        {
            // Arrange
            var controller = new HomeController();
            int number = 500;

            // Act & Assert
            var exception = Assert.Throws<Exception>(() => controller.CheckCountValue(number));
            Assert.Equal("Broj je izvan raspona", exception.Message);
        }

        [Fact]
        public void CheckCountValue_PassesSmallNumberAndReturnsView()
        {
            // Arrange
            var controller = new HomeController();
            int number = 2;

            // Act
            var result = controller.CheckCountValue(number);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
        }

        [Theory]
        [InlineData(93)]
        [InlineData(55)]
        [InlineData(43)]
        public void CheckCountValue_PassesNumbersAndReturnsView(int number)
        {
            // Arrange
            var controller = new HomeController();

            // Act & Assert
            var exception = Assert.Throws<Exception>(() => controller.CheckCountValue(number));
            Assert.Equal("Broj je izvan raspona", exception.Message);
        }
    }
}
