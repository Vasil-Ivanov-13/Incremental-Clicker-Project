using Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebProject.Data.Enums;
using WebProject.Services;

namespace Tests.Services
{
    public class ShopServiceTests
    {
        [Fact]
        public void BuyItem_EnoughGold_AddsItemAndTakesGold()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context, gold: 100);
            var item = MockedDb.AddItem(context, baseCost: 20);
            var service = new ShopService(context);

            var result = service.BuyItem("user-1", item.Id);

            Assert.Equal(BuyItemErrorList.Success, result);
            Assert.Equal(80, context.Players.Single().Gold);
            Assert.Equal(1, context.PlayersItems.Single().CurrentLevel);
        }

        [Fact]
        public void BuyItem_NotEnoughGold_ChangesNothing()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context, gold: 5);
            var item = MockedDb.AddItem(context, baseCost: 20);
            var service = new ShopService(context);

            var result = service.BuyItem("user-1", item.Id);

            Assert.Equal(BuyItemErrorList.NotEnoughGold, result);
            Assert.Equal(5, context.Players.Single().Gold);
            Assert.Empty(context.PlayersItems);
        }

        [Fact]
        public void BuyItem_AlreadyOwned_ReturnsAlreadyOwned()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context, gold: 100);
            var item = MockedDb.AddItem(context);
            MockedDb.Own(context, player, item);
            var service = new ShopService(context);

            Assert.Equal(BuyItemErrorList.ItemAlreadyOwned, service.BuyItem("user-1", item.Id));
            Assert.Equal(100, context.Players.Single().Gold);
        }

        [Fact]
        public void BuyItem_UnknownItem_ReturnsItemNotFound()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context);
            var service = new ShopService(context);

            Assert.Equal(BuyItemErrorList.ItemNotFound, service.BuyItem("user-1", 999));
        }

        [Fact]
        public void BuyUpgrade_EnoughGold_RaisesLevelAndTakesGold()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context, gold: 100);
            var upgrade = MockedDb.AddUpgrade(context, baseCost: 10, costGrowth: 5);
            MockedDb.OwnUpgrade(context, player, upgrade, level: 1);
            var service = new ShopService(context);

            var result = service.BuyUpgrade("user-1", upgrade.Id);

            Assert.Equal(BuyUpgradeResult.Success, result);
            Assert.Equal(2, context.PlayersStatUpgrades.Single().CurrentLevel);
            Assert.Equal(90, context.Players.Single().Gold);
        }

        [Fact]
        public void BuyUpgrade_NotEnoughGold_ReturnsNotEnoughGold()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context, gold: 1);
            var upgrade = MockedDb.AddUpgrade(context, baseCost: 10);
            MockedDb.OwnUpgrade(context, player, upgrade);
            var service = new ShopService(context);

            Assert.Equal(BuyUpgradeResult.NotEnoughGold, service.BuyUpgrade("user-1", upgrade.Id));
            Assert.Equal(1, context.PlayersStatUpgrades.Single().CurrentLevel);
        }

        [Fact]
        public void BuyUpgrade_AtMaxLevel_ReturnsMaxLevelReached()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context, gold: 1000);
            var upgrade = MockedDb.AddUpgrade(context, maxLevel: 3);
            MockedDb.OwnUpgrade(context, player, upgrade, level: 3);
            var service = new ShopService(context);

            Assert.Equal(BuyUpgradeResult.MaxLevelReached, service.BuyUpgrade("user-1", upgrade.Id));
        }

        [Fact]
        public void BuyUpgrade_UnknownUpgrade_ReturnsUpgradeNotFound()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context);
            var service = new ShopService(context);

            Assert.Equal(BuyUpgradeResult.UpgradeNotFound, service.BuyUpgrade("user-1", 999));
        }

        [Fact]
        public void UpgradeItem_OwnedItemEnoughGold_RaisesLevel()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context, gold: 1000);
            var item = MockedDb.AddItem(context);
            MockedDb.Own(context, player, item, level: 1);
            var service = new ShopService(context);

            var result = service.UpgradeItem("user-1", item.Id);

            Assert.Equal(UpgradeItemResult.Success, result);
            Assert.Equal(2, context.PlayersItems.Single().CurrentLevel);
            Assert.True(context.Players.Single().Gold < 1000);
        }

        [Fact]
        public void UpgradeItem_NotOwned_ReturnsItemNotFound()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context, gold: 1000);
            var item = MockedDb.AddItem(context);
            var service = new ShopService(context);

            Assert.Equal(UpgradeItemResult.ItemNotFound, service.UpgradeItem("user-1", item.Id));
        }

        [Fact]
        public void UpgradeItem_AtMaxLevel_ReturnsMaxLevelReached()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context, gold: 1000);
            var item = MockedDb.AddItem(context, maxLevel: 4);
            MockedDb.Own(context, player, item, level: 4);
            var service = new ShopService(context);

            Assert.Equal(UpgradeItemResult.MaxLevelReached, service.UpgradeItem("user-1", item.Id));
        }

        [Fact]
        public void UpgradeItem_PriceShownMatchesPriceCharged()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context, gold: 1000);
            var item = MockedDb.AddItem(context, baseCost: 20);
            MockedDb.Own(context, player, item, level: 2);
            var service = new ShopService(context);

            var shown = service.GetOwnedItems("user-1", 1, 8, null, null).Items.Single().CurrentCost;
            service.UpgradeItem("user-1", item.Id);

            Assert.Equal(1000 - shown, context.Players.Single().Gold);
        }

        [Fact]
        public void ViewShop_OwnedItemIsNotListed()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context);
            var owned = MockedDb.AddItem(context, "Owned Sword");
            MockedDb.AddItem(context, "Free Sword");
            MockedDb.Own(context, player, owned);
            var service = new ShopService(context);

            var model = service.ViewShop("user-1", ItemTypeEnums.Weapon, 1, 8);

            Assert.Single(model.Items);
            Assert.Equal("Free Sword", model.Items[0].Name);
        }

        [Fact]
        public void ViewShop_PageBeyondEnd_ClampsToLastPage()
        {
            using var context = MockedDb.Create();
            MockedDb.AddPlayer(context);
            MockedDb.AddItem(context, "A");
            MockedDb.AddItem(context, "B");
            MockedDb.AddItem(context, "C");
            var service = new ShopService(context);

            var model = service.ViewShop("user-1", ItemTypeEnums.Weapon, 99, 2);

            Assert.Equal(2, model.Page);
            Assert.Equal(2, model.PageCount);
            Assert.Single(model.Items);
        }

        [Fact]
        public void GetOwnedItems_SearchAndTypeTogether_BothApply()
        {
            using var context = MockedDb.Create();
            var player = MockedDb.AddPlayer(context);
            MockedDb.Own(context, player, MockedDb.AddItem(context, "Rusty Sword", ItemTypeEnums.Weapon));
            MockedDb.Own(context, player, MockedDb.AddItem(context, "Rusty Helmet", ItemTypeEnums.Armour));
            MockedDb.Own(context, player, MockedDb.AddItem(context, "Steel Sword", ItemTypeEnums.Weapon));
            var service = new ShopService(context);

            var model = service.GetOwnedItems("user-1", 1, 8, "Rusty", ItemTypeEnums.Weapon);

            Assert.Single(model.Items);
            Assert.Equal("Rusty Sword", model.Items[0].Name);
        }
    }
}
