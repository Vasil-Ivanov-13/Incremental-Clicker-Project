using WebProject.Data.Enums;
using WebProject.Services;
using WebProject.ViewModels;
using Data.Enums;
using static WebProject.Common.EntityValidations;

namespace Tests.Services
{

    public class PlayerServiceTests
    {
        [Fact]
        public void UserHasCharacter_KnownUser_ReturnsTrue()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context, "user-1");
            var service = new PlayerService(context);

            Assert.True(service.UserHasCharacter("user-1"));
        }

        [Fact]
        public void UserHasCharacter_UnknownUser_ReturnsFalse()
        {
            using var context = MockedDb.Create();
            var service = new PlayerService(context);

            Assert.False(service.UserHasCharacter("nobody"));
        }

        [Fact]
        public void GetPlayer_UnknownUser_Throws()
        {
            using var context = MockedDb.Create();
            var service = new PlayerService(context);

            Assert.Throws<InvalidOperationException>(() => service.GetPlayer("nobody"));
        }

         [Fact]
         public void CreateCharacter_Warrior_UsesWarriorStatsAndCreatesUpgradeRows()
         {
             using var context = MockedDb.Create();
             MockedDb.AddUpgrade(context);
             MockedDb.AddUpgrade(context);
             var service = new PlayerService(context);
        
             service.CreateCharacter("user-1", new CreatePlayerViewModel
             {
                 Name = "Conan",
                 CharacterClass = ClassEnums.Warrior
             });
        
             var player = context.Players.Single();
             Assert.Equal(WarriorStrength, player.Strength);
             Assert.Equal(WarriorHealth, player.Hitpoints);
             Assert.Equal(1, player.Level);
             Assert.Equal(2, context.PlayersStatUpgrades.Count(p => p.PlayerId == player.Id));
         }

        [Fact]
        public void RenameCharacter_ChangesName()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context, "user-1");
            var service = new PlayerService(context);

            service.RenameCharacter("user-1", "NewName");

            Assert.Equal("NewName", context.Players.Single().Name);
        }
    }
}
