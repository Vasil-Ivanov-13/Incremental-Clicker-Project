using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Admin;
using WebProject.Data.Models;
using WebProject.Services;
using WebProject.ViewModels;

namespace Services
{
    public class AdminService : IAdminService
    {
        private readonly WebProjectDbContext dbContext;
        private readonly ItemHelperService itemHelper;
        private readonly PlayerService playerService;


        public AdminService(WebProjectDbContext context, ItemHelperService itemHelper, PlayerService playerService)
        {
            this.dbContext = context;
            this.itemHelper = itemHelper;
            this.playerService = playerService;
  
        }
        public AdminPlayersViewModel ShowPlayer(int id)
        {
            if(!dbContext.Players.Any(p => p.Id == id))
            {
                return null;
            }
            Player current = playerService.GetPlayer(id.ToString());
            PlayerStatsViewModel player = new();
            
            {
                ShowPlayerViewModel pModel = itemHelper.GetEquippedPlayerStats(current);
                InventoryViewModel inventory = itemHelper.GetInventory(current);
            }

            AdminPlayersViewModel model = new AdminPlayersViewModel
            {
                ChosenPlayerId = id,
                Player = player

            };
            

            return model;
        }
    }
}
