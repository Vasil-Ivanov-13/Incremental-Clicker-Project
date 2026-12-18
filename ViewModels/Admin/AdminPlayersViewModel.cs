using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebProject.ViewModels;

namespace ViewModels.Admin
{
    public class AdminPlayersViewModel
    {

        public PlayerStatsViewModel Player;
        public int ChosenPlayerId { get; set; }
    }
}
