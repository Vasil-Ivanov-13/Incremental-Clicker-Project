using System.ComponentModel.DataAnnotations;
using WebProject.Data.Enums;

namespace WebProject.Data.Models
{
    public class StatUpgrade
    {
        [Key]
        public int StatUpgradeId { get; set; }

        [Required]
        public string Name { get; set; } = null!;
        public int MaxLevel { get; set; } = 6;
        //Is minlevel requierd TODO
        [Required]
        public StatEnums StatusToUpdate { get; set; } 

        public double BaseCost { get; set; }

        public double CostGrowth { get; set; }

        public double UpgradeValue { get; set; }  //0.9 + 0.1 * CurrentLevel; with max lvl of 6 max is 50% increase.
        // See how to implement upgradable stats.
    }
}
