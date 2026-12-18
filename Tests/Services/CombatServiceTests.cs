using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebProject.Services;

namespace Tests.Services
{
    public class CombatServiceTests
    {
        private const int Runs = 100;

        [Fact]
        public void CombatLoop_UnknownUser_Throws()
        {
            using var context = MockedDb.Create();
            var service = new CombatService(context);

            Assert.Throws<InvalidOperationException>(() => service.CombatLoop("nobody"));
        }

        [Fact]
        public void CombatLoop_StrongPlayer_WinsAndGetsRewards()
        {
            for (int run = 0; run < Runs; run++)
            {
                using var context = MockedDb.Create();
                MockedDb.AddPlayer(context, gold: 100, strength: 1000);
                var service = new CombatService(context);

                var log = service.CombatLoop("user-1");

                var player = context.Players.Single();
                Assert.Contains(log, line => line.Contains("Foe vanquished"));
                Assert.InRange(player.Gold, 110, 120);
                Assert.InRange(player.Experience, 3, 6);
                Assert.Equal(1, player.Level);
            }
        }

        [Fact]
        public void CombatLoop_WinWithEnoughExperience_PlayerLevelsUp()
        {
            for (int run = 0; run < Runs; run++)
            {
                using var context = MockedDb.Create();
                var player = MockedDb.AddPlayer(context, strength: 1000, hitpoints: 10);
                player.Experience = 9;
                context.SaveChanges();
                var service = new CombatService(context);

                var log = service.CombatLoop("user-1");

                var saved = context.Players.Single();
                Assert.Contains(log, line => line.Contains("leveled up"));
                Assert.Equal(2, saved.Level);
                Assert.Equal(20, saved.Hitpoints);
                Assert.InRange(saved.Experience, 2, 5);
            }
        }

        [Fact]
        public void CombatLoop_WeakPlayer_LosesAndEscapesWithoutExperience()
        {
            for (int run = 0; run < Runs; run++)
            {
                using var context = MockedDb.Create();
                MockedDb.AddPlayer(context, gold: 100, strength: 1, hitpoints: 1);
                var service = new CombatService(context);

                var log = service.CombatLoop("user-1");

                var player = context.Players.Single();
                Assert.Contains(log, line => line.Contains("managed to escape"));
                Assert.InRange(player.Gold, 101, 102);
                Assert.Equal(0, player.Experience);
                Assert.Equal(1, player.Level);
            }
        }

        [Fact]
        public void CombatLoop_OwnedStrengthItem_TurnsWeakPlayerIntoWinner()
        {
            for (int run = 0; run < Runs; run++)
            {
                using var context = MockedDb.Create();
                var player = MockedDb.AddPlayer(context, strength: 1, hitpoints: 1);
                var item = MockedDb.AddItem(context, primaryStat: 1000, statGrowth: 0);
                MockedDb.Own(context, player, item, level: 1);
                var service = new CombatService(context);

                var log = service.CombatLoop("user-1");

                Assert.Contains(log, line => line.Contains("Foe vanquished"));
            }
        }

        [Fact]
        public void CombatLoop_DoesNotStoreEnemiesInDatabase()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context, strength: 1000);
            var service = new CombatService(context);

            service.CombatLoop("user-1");

            Assert.Empty(context.Enemies);
        }
    }
}

