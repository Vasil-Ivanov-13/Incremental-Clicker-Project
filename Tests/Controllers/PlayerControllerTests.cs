using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebProject.Controllers;
using WebProject.Data.Enums;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;

namespace Tests.Controllers
{
    public class PlayerControllerTests
    {
        private const string UserId = MockControllerStartUp.TestUserId;

        private readonly Mock<IPlayerService> playerService = new();

        private PlayerController CreateController(bool userHasCharacter = true)
        {
            playerService
                .Setup(service => service.UserHasCharacter(It.IsAny<string>()))
                .Returns(userHasCharacter);

            var controller = new PlayerController(playerService.Object);
            MockControllerStartUp.Attach(controller);
            return controller;
        }

        [Fact]
        public void Index_ReturnsView()
        {
            var controller = CreateController();

            Assert.IsType<ViewResult>(controller.Index());
        }

        [Fact]
        public void CreatePlayerGet_UserAlreadyHasCharacter_RedirectsToPlayerDetails()
        {
            var controller = CreateController(userHasCharacter: true);

            var result = controller.CreatePlayer();

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("PlayerDetails", redirect.ActionName);
        }

        [Fact]
        public void CreatePlayerGet_NoCharacter_ReturnsEmptyForm()
        {
            var controller = CreateController(userHasCharacter: false);

            var result = controller.CreatePlayer();

            var view = Assert.IsType<ViewResult>(result);
            Assert.IsType<CreatePlayerViewModel>(view.Model);
        }

        [Fact]
        public void CreatePlayerPost_InvalidModel_ReturnsSameViewAndCreatesNothing()
        {
            var controller = CreateController(userHasCharacter: false);
            var model = new CreatePlayerViewModel();
            controller.ModelState.AddModelError("Name", "Required");

            var result = controller.CreatePlayer(model);

            var view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
            playerService.Verify(
                service => service.CreateCharacter(It.IsAny<string>(), It.IsAny<CreatePlayerViewModel>()),
                Times.Never);
        }

        [Fact]
        public void CreatePlayerPost_ValidModel_CreatesCharacterAndRedirects()
        {
            var controller = CreateController(userHasCharacter: false);
            var model = new CreatePlayerViewModel { Name = "Conan", CharacterClass = ClassEnums.Warrior };

            var result = controller.CreatePlayer(model);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("PlayerDetails", redirect.ActionName);
            playerService.Verify(service => service.CreateCharacter(UserId, model), Times.Once);
        }

        [Fact]
        public void RemovePlayer_UserHasCharacter_RemovesAndRedirectsToCreate()
        {
            var controller = CreateController(userHasCharacter: true);

            var result = controller.RemovePlayer();

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("CreatePlayer", redirect.ActionName);
            playerService.Verify(service => service.RemoveCharacter(UserId), Times.Once);
        }

        [Fact]
        public void RemovePlayer_NoCharacter_RemovesNothing()
        {
            var controller = CreateController(userHasCharacter: false);

            var result = controller.RemovePlayer();

            Assert.IsType<RedirectToActionResult>(result);
            playerService.Verify(service => service.RemoveCharacter(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void PlayerDetails_NoCharacter_RedirectsToCreatePlayer()
        {
            var controller = CreateController(userHasCharacter: false);

            var result = controller.PlayerDetails();

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("CreatePlayer", redirect.ActionName);
        }

        [Fact]
        public void PlayerDetails_UserHasCharacter_ReturnsViewWithStatusPage()
        {
            var controller = CreateController();
            var model = new PlayerStatsViewModel();
            playerService.Setup(service => service.GetStatusPage(UserId)).Returns(model);

            var result = controller.PlayerDetails();

            var view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
        }

        [Fact]
        public void RenamePlayer_ValidName_RenamesAndSetsSuccessMessage()
        {
            var controller = CreateController();

            var result = controller.RenamePlayer(new RenameViewModel { NewName = "Hero" });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("PlayerDetails", redirect.ActionName);
            playerService.Verify(service => service.RenameCharacter(UserId, "Hero"), Times.Once);
            Assert.Equal("Character renamed.", controller.TempData["Success"]);
        }

        [Fact]
        public void RenamePlayer_InvalidName_SetsErrorAndDoesNotRename()
        {
            var controller = CreateController();
            controller.ModelState.AddModelError("NewName", "Too short");

            var result = controller.RenamePlayer(new RenameViewModel { NewName = "x" });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("PlayerDetails", redirect.ActionName);
            Assert.Equal("Name must be between 2 and 15 characters.", controller.TempData["Error"]);
            playerService.Verify(
                service => service.RenameCharacter(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public void RenamePlayer_NoCharacter_RenamesNothing()
        {
            var controller = CreateController(userHasCharacter: false);

            var result = controller.RenamePlayer(new RenameViewModel { NewName = "Hero" });

            Assert.IsType<RedirectToActionResult>(result);
            playerService.Verify(
                service => service.RenameCharacter(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }
    }
}
