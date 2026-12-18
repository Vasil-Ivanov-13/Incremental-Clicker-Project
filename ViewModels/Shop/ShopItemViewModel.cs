using System.ComponentModel.DataAnnotations;
using WebProject.Data.Enums;

namespace ViewModels.Shop
{
    public class ShopItemViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Name:")]
        public string Name { get; set; } = null!;

        [Display(Name = "Price:")]
        public int BaseCost { get; set; }

        public int CurrentCost { get; set; }

        public int CurrentLevel { get; set; }

        public int MaxLevel { get; set; }

        public ItemTypeEnums Type { get; set; }

        public int PrimaryStat { get; set; }
        public StatEnums PrimaryStatType { get; set; }

        public int SecondaryStat { get; set; }
        public StatEnums? SecondaryStatType { get; set; }

  


    }
}
