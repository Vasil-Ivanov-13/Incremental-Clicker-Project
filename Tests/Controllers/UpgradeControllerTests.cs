using Data.Enums;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Upgrades;
using WebProject.Controllers;
using WebProject.Services.Interfaces;

namespace Tests.Controllers
{
    public class UpgradeControllerTests
    {
        private const string UserId = MockControllerStartUp.TestUserId;

        private readonly Mock<IShopService> shopService = new();
        private readonly Mock<IPlayerService> playerService = new();

        private UpgradeController CreateController(bool userHasCharacter = true)
        {
            playerService
                .Setup(service => service.UserHasCharacter(It.IsAny<string>()))
                .Returns(userHasCharacter);

            var controller = new UpgradeController(shopService.Object, playerService.Object);
            MockControllerStartUp.Attach(controller);
            return controller;
        }

        [Fact]
        public void Index_UserHasNoCharacter_RedirectsToCreatePlayerWithError()
        {
            var controller = CreateController(userHasCharacter: false);

            var result = controller.Index();

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("CreatePlayer", redirect.ActionName);
            Assert.Equal("Player", redirect.ControllerName);
            Assert.Equal("You need to create a character first!", controller.TempData["ErrorMessage"]);
            shopService.Verify(service => service.ViewUpgrades(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Index_UserHasCharacter_ReturnsViewWithUpgrades()
        {
            var controller = CreateController();
            var model = new UpgradesListViewModel();
            shopService.Setup(service => service.ViewUpgrades(UserId)).Returns(model);

            var result = controller.Index();

            var view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
        }

        [Fact]
        public void IndexPost_UserHasNoCharacter_RedirectsAndDoesNotBuy()
        {
            var controller = CreateController(userHasCharacter: false);

            var result = controller.Index(1);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("CreatePlayer", redirect.ActionName);
            shopService.Verify(service => service.BuyUpgrade(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }


    }
}
