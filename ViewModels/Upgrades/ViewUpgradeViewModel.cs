using WebProject.Data.Enums;

namespace ViewModels.Upgrades
{
    public class ViewUpgradeViewModel
    {
        public string Name { get; set; }
        public int Id { get; set; }

        public int MaxLevel { get; set; }

        public int CurrentLevel { get; set; }

        public StatEnums StatusToUpdate { get; set; }

        public int BaseCost { get; set; }

        public int CostGrowth { get; set; }

        public int StatGrowth { get; set; }

        public int CurrentCost { get; set; }

        public int StatFinalValue { get; set; }
    }
}
