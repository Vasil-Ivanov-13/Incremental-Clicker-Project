using WebProject.Data.Enums;

namespace WebProject.ViewModels
{
    public class ShopViewModel
    {
        public List<ShopItemViewModel> Items { get; set; }
        public ItemTypeEnums ShopType { get; set; }
        public int Gold { get; set; }
    }
}
