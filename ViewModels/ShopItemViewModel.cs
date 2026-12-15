using System.ComponentModel.DataAnnotations;
using WebProject.Data.Enums;

namespace WebProject.ViewModels
{
    public class ShopItemViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Name:")]
        public string Name { get; set; } = null!;

        [Display(Name = "Price:")]
        public int BaseCost { get; set; }
        
        public int PrimaryStat { get; set; }
        public StatEnums PrimaryStatType { get; set; }

        public int SecondaryStat { get; set; }
        public StatEnums? SecondaryStatType { get; set; }


    }
}
