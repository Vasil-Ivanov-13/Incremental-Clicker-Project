namespace WebProject.Services.Interfaces
{
    public interface IUpgradable
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public double BaseCost { get; set; }

        public double CostGrowth { get; set; }

        public double UpgradeValue { get; set; }
    }
}
