using Microsoft.EntityFrameworkCore;
using WebProject.Data.Enums;
using WebProject.Data.Models;
using WebProject.Services.Interfaces;
using WebProject.ViewModels;

namespace WebProject.Services
{
    public class CombatService : ICombatService
    {
        private readonly WebProjectDbContext dbContext;
        private readonly PlayerService playerService;
        private readonly ItemHelperService itemHelper;
        public CombatService(WebProjectDbContext context)
        {
            this.dbContext = context;
            this.playerService = new PlayerService(context);
            this.itemHelper = new ItemHelperService(context);
        }
        public List<string> CombatLoop(string userId)
        {
            
            List<string> resultStringList = new List<string>();
            Player currentPlayer = playerService.GetPlayer(userId);
            
            
            ShowPlayerViewModel equippedPlayer = itemHelper.GetEquippedPlayerStats(currentPlayer);

            int playerHitpoints = equippedPlayer.Health;
            int playerStrength = equippedPlayer.Strength;
            int playerDamage = equippedPlayer.BaseDamage;
            int playerExperience = equippedPlayer.Experience;
            int playerLevel = equippedPlayer.Level;
            // Taking inventory of the best player items' stats for combat calculations.
            //TODO add upgrades in a similar way and think about moving this process to a helper method.
            //check if there is an enemy at all.


            if (dbContext.Enemies.Any(e => e.IsAlive))
            {
                //Player stats start                
                
                //Player stats end


                //Enemy stats start

                Enemy currentEnemy = dbContext.Enemies
                    .Where(e => e.IsAlive)
                    .OrderBy(e => e.Id)
                    .First();


                int enemyHitpoints = currentEnemy.Hitpoints;
                
                int enemyLevel = currentEnemy.Level;
                
                int enemyDamage = currentEnemy.DamagePoints;

                //Enemy stats end

                //Combat loop start
                int playerInstanceDamage = 0;

                while (true)
                {
                    
                    
                    playerInstanceDamage = playerDamage + PlayerDealDamage(playerStrength);
                    
                    enemyHitpoints -= playerInstanceDamage;

                    resultStringList.Add($"Enemy was dealt {playerInstanceDamage} damage by {currentPlayer.Name}.");
                    

                    if (enemyHitpoints <= 0)
                    {
                        //enemy dead, add xp, gold, loot, etc

                        currentEnemy.IsAlive = false;


                        currentPlayer.Experience += (enemyLevel * 3);
                        playerExperience += (enemyLevel * 3); // updating local 

                        currentPlayer.Gold += (enemyLevel * 10);
                        resultStringList.Add($"Foe vanquished!");

                        if (currentPlayer.Experience >= currentPlayer.Level * 10)
                        {
                            currentPlayer.Experience = playerExperience - (currentPlayer.Level * 10);
                            currentPlayer.Hitpoints += 10 * playerLevel;
                            currentPlayer.Level += 1;

                            playerLevel += 1; // updating local
                           
                            

                            
                            resultStringList.Add($"{currentPlayer.Name} leveled up to level {playerLevel}!");
                            resultStringList.Add($"{currentPlayer.Name}'s stats increased!");

                            

                        }

                        dbContext.SaveChanges();

                        return resultStringList;

                    }

                    playerHitpoints -= enemyDamage;
                    resultStringList.Add($"{currentPlayer.Name} was dealt {enemyDamage} damage by the enemy.");
                    if (playerHitpoints <= 0)
                    {
                        resultStringList.Add($"{currentPlayer.Name} was nearly killed...");
                        currentPlayer.Gold += (enemyLevel);
                        resultStringList.Add($"{currentPlayer.Name} managed to escape.");
                        //player dead, less gold, no xp, message
                        dbContext.SaveChanges();
                        return resultStringList;
                    }



                }

                //Combat loop end

            }
            else
            {
                resultStringList.Add("No enemy available for combat. Going deeper...");

                dbContext.Enemies.RemoveRange(dbContext.Enemies);
                for (int i = 0; i < 3; i++)
                {
                   Enemy enemy = GenerateEnemy(playerLevel, i);
                    dbContext.Enemies.Add(enemy);


                }

                dbContext.SaveChanges();

                return resultStringList;
            }

            
        }
        private int PlayerDealDamage(double strength)
        {
            int damage = 0;
            for (int i = 0; i < strength; i++)
            {
                damage += Random.Shared.Next(1, 7);
            }



            return damage;
        }

        private Enemy GenerateEnemy(double playerLevel, double iterator)
        {
            int enemyLevel = Random.Shared.Next(1, (int)(playerLevel + iterator));
            Enemy genEnemy = new()
            {
                Level = enemyLevel,
                DamagePoints = enemyLevel * 3,
                Hitpoints = 10 + enemyLevel * 20,
                IsAlive = true,

            };
            return genEnemy;
        }


    }
}
