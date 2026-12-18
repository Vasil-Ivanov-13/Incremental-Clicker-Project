using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebProject.Data.Enums;
using WebProject.Data.Models;

namespace Tests
{
    public class MockedDb
    {
        public static WebProjectDbContext Create()
        {
            var options = new DbContextOptionsBuilder<WebProjectDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new WebProjectDbContext(options);
        }

        public static Player AddPlayer(WebProjectDbContext context, string userId = "user-1", int gold = 100,
            int strength = 1, int hitpoints = 10, int baseDamage = 0, int damageReduction = 0)
        {
            var player = new Player
            {
                Name = "Tester",
                UserId = userId,
                Gold = gold,
                Level = 1,
                Strength = strength,
                Hitpoints = hitpoints,
                BaseDamage = baseDamage,
                DamageReduction = damageReduction
            };
            context.Players.Add(player);
            context.SaveChanges();
            return player;
        }

        public static Item AddItem(WebProjectDbContext context, string name = "Rusty Sword",
            ItemTypeEnums type = ItemTypeEnums.Weapon, int baseCost = 20, int costGrowth = 2,
            int maxLevel = 6, int primaryStat = 5, int statGrowth = 3)
        {
            var item = new Item
            {
                ItemName = name,
                ItemType = type,
                BaseCost = baseCost,
                CostGrowth = costGrowth,
                MaxLevel = maxLevel,
                PrimaryStat = primaryStat,
                StatGrowth = statGrowth,
                PrimaryStatType = StatEnums.Strength
            };
            context.Items.Add(item);
            context.SaveChanges();
            return item;
        }

        public static void Own(WebProjectDbContext context, Player player, Item item, int level = 1)
        {
            context.PlayersItems.Add(new PlayersItems
            { PlayerId = player.Id,
                ItemId = item.Id,
                CurrentLevel = level
            });
            context.SaveChanges();
        }

        public static StatUpgrade AddUpgrade(WebProjectDbContext context, int baseCost = 10, int costGrowth = 5, int maxLevel = 5)
        {
            var upgrade = new StatUpgrade
            {
                Name = "Test upgrade",
                BaseCost = baseCost,
                CostGrowth = costGrowth,
                MaxLevel = maxLevel,
                UpgradeValue = 2,
                StatusToUpdate = StatEnums.Strength
            };
            context.Upgrades.Add(upgrade);
            context.SaveChanges();
            return upgrade;
        }

        public static void OwnUpgrade(WebProjectDbContext context, Player player, StatUpgrade upgrade, int level = 1)
        {
            context.PlayersStatUpgrades.Add(new PlayersStatUpgrades
            {
                PlayerId = player.Id,
                StatUpgradeId = upgrade.Id,
                CurrentLevel = level
            });
            context.SaveChanges();
        }
    }
}

