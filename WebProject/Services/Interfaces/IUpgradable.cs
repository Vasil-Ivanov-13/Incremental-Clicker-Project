namespace WebProject.Services.Interfaces
{
    public interface IUpgradable
    {
        public string Name { get; set; }
        public int CurrentLevel { get; set; }

        public int MaxLevel { get; set; }
        //Is minlevel requierd TODO
        public double BaseCost { get; set; }

        public double CostGrowth { get; set; }

        public double UpgradeValue { get; set; }
        // See how to implement upgradable stats.
    }
}
