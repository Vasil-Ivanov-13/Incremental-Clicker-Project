using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Enums
{
    public enum UpgradeItemResult
    {
        Success = 0,
        NotEnoughGold = 1,
        ItemNotFound = 2,
        MaxLevelReached = 3
    }
}
