using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Enums
{
    public enum BuyUpgradeResult
    {
        Success = 0,
        NotEnoughGold = 1,
        UpgradeNotFound = 2,
        MaxLevelReached = 3
    }
}
