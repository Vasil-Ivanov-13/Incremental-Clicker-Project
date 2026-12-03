using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebProject.Data.Enums;
using static WebProject.Common.EntityValidations;

namespace WebProject.Data.Models
{
    public class Item
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(ItemNameMaxLength)]
        public string ItemName { get; set; } = null!;

        public ItemTypeEnums ItemType { get; set; }
        public double BaseCost { get; set; }
        public double CostGrowth { get; set; }

        public int MaxLevel { get; set; } = 6;
        public int PrimaryStat { get; set; }
        public double StatGrowth { get; set; }
        public StatEnums PrimaryStatType { get; set; }

        public int SecondaryStat { get; set; }
        public StatEnums? SecondaryStatType { get; set; }

    }
}
