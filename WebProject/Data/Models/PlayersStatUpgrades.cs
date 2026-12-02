using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebProject.Data.Models
{
    public class PlayersStatUpgrades
    {
        [Required]
        [ForeignKey(nameof(Player))]
        public int PlayerId { get; set; }

        public virtual Player Player { get; set; } = null!;
        [Required]
        [ForeignKey(nameof(StatUpgrade))]
        public int StatUpgradeId { get; set; }

        public virtual StatUpgrade StatUpgrade { get; set; } = null!;

        public int CurrentLevel { get; set; } = 1;

    }
 
}
