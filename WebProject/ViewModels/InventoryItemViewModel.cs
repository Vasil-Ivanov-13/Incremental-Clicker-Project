using WebProject.Data.Enums;

namespace WebProject.ViewModels
{
    public class InventoryItemViewModel
    {
        public string Name { get; set; } = null!;
        public int CurrentLevel { get; set; }

        public double PrimaryStat { get; set; }
        public StatEnums PrimaryStatType { get; set; }

        public double SecondaryStat { get; set; }
        public StatEnums? SecondaryStatType { get; set; }


    }
}
