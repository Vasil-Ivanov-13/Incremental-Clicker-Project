using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Shop;
using WebProject.Controllers;
using WebProject.Data.Enums;
using WebProject.Services.Interfaces;

namespace Tests.Controllers
{
    public class ShopControllerTests
    {
        private const string TestUserId = "test-user-id";

        private readonly Mock<IShopService> shopService = new();
        private readonly Mock<IPlayerService> playerService = new();

        private ShopController CreateController(bool userHasCharacter = true)
        {
            playerService
                .Setup(p => p.UserHasCharacter(It.IsAny<string>()))
                .Returns(userHasCharacter);

            var controller = new ShopController(shopService.Object, playerService.Object);

          
            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, TestUserId) };
            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"))
            };

            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            return controller;
        }

        [Fact]
        public void ViewShop_UserHasNoCharacter_RedirectsToCreatePlayer()
        {
            var controller = CreateController(userHasCharacter: false);

            var result = controller.ViewShop(ItemTypeEnums.Weapon, 1);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("CreatePlayer", redirect.ActionName);
            Assert.Equal("Player", redirect.ControllerName);
        }

        [Fact]
        public void ViewShop_UserHasCharacter_ReturnsViewWithModel()
        {
            var controller = CreateController();
            var model = new ShopViewModel(new List<ShopItemViewModel>(), ItemTypeEnums.Weapon, 1, 8, 1);

            shopService
                .Setup(s => s.ViewShop(TestUserId, ItemTypeEnums.Weapon, 1, It.IsAny<int>()))
                .Returns(model);

            var result = controller.ViewShop(ItemTypeEnums.Weapon, 1);

            var view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
        }

        [Fact]
        public void BuyItem_NotEnoughGold_SetsErrorMessageAndRedirects()
        {
            var controller = CreateController();
            shopService
                .Setup(s => s.BuyItem(TestUserId, 5))
                .Returns(BuyItemErrorList.NotEnoughGold);

            var result = controller.BuyItem(5, ItemTypeEnums.Weapon, 1);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("ViewShop", redirect.ActionName);
            Assert.Equal("Not enough gold.", controller.TempData["ErrorMessage"]);
            Assert.False(controller.TempData.ContainsKey("SuccessMessage"));
        }

        [Fact]
        public void BuyItem_Success_SetsSuccessMessageAndKeepsTabAndPage()
        {
            var controller = CreateController();
            shopService
                .Setup(s => s.BuyItem(TestUserId, 5))
                .Returns(BuyItemErrorList.Success);

            var result = controller.BuyItem(5, ItemTypeEnums.Armour, 2);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Item purchased successfully!", controller.TempData["SuccessMessage"]);
            Assert.Equal(ItemTypeEnums.Armour, redirect.RouteValues!["type"]);
            Assert.Equal(2, redirect.RouteValues["page"]);
        }
    }
}
    