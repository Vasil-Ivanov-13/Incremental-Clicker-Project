using WebProject.Data.Enums;

namespace WebProject.ViewModels
{
    public class ShopViewModel
    {
        public ShopViewModel(List<ShopItemViewModel> items, ItemTypeEnums shopType, int page, int pageSize, int totalPages)
        {
            Items = items;
            ShopType = shopType;
            Page = page;
            PageCount = totalPages;
        }
        public List<ShopItemViewModel> Items { get; set; }
        public ItemTypeEnums ShopType { get; set; }
        public int Gold { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }

        

    }
}
