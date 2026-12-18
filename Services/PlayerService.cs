using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebProject.Data.Models;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;
using static WebProject.Common.EntityValidations;

namespace WebProject.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly WebProjectDbContext dbContext;
        private readonly ItemHelperService itemHelper;
        public PlayerService(WebProjectDbContext context)
        {
            this.dbContext = context;
            this.itemHelper = new ItemHelperService(context);
        }
        public bool UserHasCharacter(string userId)
        {
            bool result =
                dbContext
                .Players
                .Any(p => p.UserId == userId);

                return result;
        }

        public Player GetPlayer(string userId)
        {
            Player player = dbContext.Players.First(p => p.UserId == userId);
            return player;
        }



        public void CreateCharacter(string userId, CreatePlayerViewModel model)
        {
            int strength = 0;
            int health = 0;

            switch (model.CharacterClass)
            {
                case Data.Enums.ClassEnums.Basic:
                    strength = BasicStrength;
                    health = BasicHealth;
                    break;
                case Data.Enums.ClassEnums.Warrior:
                    strength = WarriorStrength;
                    health = WarriorHealth;
                    break;
                case Data.Enums.ClassEnums.Rogue:
                    strength = RogueStrength;
                    health = RogueHealth;
                    break;
                default:

                    break;
            }
            Player player = new()
            {
                Name = model.Name,
                CharacterType = model.CharacterClass,
                UserId = userId,
                Experience = 0,
                Gold = 0,
                Hitpoints = health,
                Level = 1,
                Strength = strength,
                DamageReduction = 0,
                BaseDamage = 0,
            };

            dbContext.Players.Add(player);
            dbContext.Enemies.RemoveRange(dbContext.Enemies);

            dbContext.SaveChanges();
            foreach (StatUpgrade upgrade in dbContext.Upgrades)
            {
                PlayersStatUpgrades entry = new()
                {
                    PlayerId = player.Id,
                    CurrentLevel = 1,
                    StatUpgradeId = upgrade.Id,

                };


                dbContext.PlayersStatUpgrades.Add(entry);

            }
            dbContext.SaveChanges();
        }
        
        public void RemoveCharacter(string userId)
        {
            throw new NotImplementedException();
        }

        public void RenameCharacter(string userId, string rename)
        {
            Player currentPlayer = dbContext.Players.First(p => p.UserId == userId);
            currentPlayer.Name = rename;
            dbContext.SaveChanges();

        }

        public PlayerStatsViewModel GetStatusPage(string userId)
        {
            Player player = GetPlayer(userId);
            ShowPlayerViewModel equipPlayer = itemHelper.GetEquippedPlayerStats(player);
            PlayerStatsViewModel statusPage = new()
            {
                Player = equipPlayer,
                Inventory = itemHelper.GetInventory(player)

            };


            return statusPage;
        }
    }
    
}
