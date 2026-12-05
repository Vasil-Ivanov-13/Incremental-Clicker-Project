using WebProject.Data.Enums;

namespace WebProject.ViewModels
{
    public class ShopItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public int BaseCost { get; set; }
        public double PrimaryStat { get; set; }
        public StatEnums PrimaryStatType { get; set; }

        public double SecondaryStat { get; set; }
        public StatEnums? SecondaryStatType { get; set; }


    }
}
