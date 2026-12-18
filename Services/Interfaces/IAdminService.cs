using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Admin;

namespace Services.Interfaces
{
    public interface IAdminService
    {
        AdminPlayersViewModel ShowPlayer(int? id);
        AdminPlayersViewModel GetAllPlayerIds();
        
    }
}
