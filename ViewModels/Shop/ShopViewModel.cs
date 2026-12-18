using WebProject.Data.Enums;

namespace ViewModels.Shop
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
        public ShopViewModel(List<ShopItemViewModel> items, int page, int pageSize, int totalPages)
        {
            Items = items;
            Page = page;
            PageCount = totalPages;
        }
        public List<ShopItemViewModel> Items { get; set; }
        public ItemTypeEnums ShopType { get; set; }
        public int Gold { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
        public string? SearchName { get; set; }

        public ItemTypeEnums? FilterType { get; set; }



    }
}
