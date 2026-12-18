using System.ComponentModel.DataAnnotations;
using WebProject.Data.Enums;

namespace WebProject.Data.Models
{
    public class StatUpgrade
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;
        public int MaxLevel { get; set; } = 6;
        
        [Required]
        public StatEnums StatusToUpdate { get; set; } 

        public int BaseCost { get; set; }

        public int CostGrowth { get; set; }

        public int UpgradeValue { get; set; }
    }
}
