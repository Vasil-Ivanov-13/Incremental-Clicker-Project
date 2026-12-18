using System.ComponentModel.DataAnnotations;
using WebProject.Data.Enums;

namespace WebProject.ViewModels
{
    public class InventoryItemViewModel
    {

        [Display(Name = "Name")]
        public string Name { get; set; } = null!;

        public int Id { get; set; }

        public ItemTypeEnums ItemType { get; set; }

        [Display(Name = "Primary Stat")]
        public StatEnums PrimaryStatType { get; set; }
        
        public int ItemPrimaryStat { get; set; }


        [Display(Name = "Secondary Stat")]
        public StatEnums? SecondaryStatType { get; set; }
        public int ItemSecondaryStat { get; set; }

        public int CurrentLevel { get; set; } 
        public int MaxLevel { get; set; }

        public int StatGrowth { get; set; }
    }
}
