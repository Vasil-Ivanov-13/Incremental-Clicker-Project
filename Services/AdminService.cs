
using Services.Interfaces;
using ViewModels.Admin;
using WebProject.Data.Models;

namespace WebProject.Services
{
    public class AdminService : IAdminService
    {
        private readonly WebProjectDbContext dbContext;

        public AdminService(WebProjectDbContext context)
        {
            dbContext = context;
        }

        public AdminPlayersViewModel GetAllPlayerIds()
        {
            var playerIds = dbContext.Players
                .Select(p => p.Id)
                .ToList();

            var model = new AdminPlayersViewModel
            {
                AllIds = playerIds
            };

            return model;
        }

        public AdminPlayersViewModel ShowPlayer(int? id)
        {
            throw new NotImplementedException();
        }
    }
}
