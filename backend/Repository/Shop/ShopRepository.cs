using CSLib.Database;
using Repository.Shop.Sql;

namespace Repository.Shop;

public sealed class ShopRepository(IDatabase database)
{
    public async Task<ItemRow> SelectItemOne(string itemId)
    {
        var param = new { item_id = itemId };
        var items = await database.Select<ItemRow>(ShopSQL.SelectItemOne(), param);
        return items.Single();                                   
    }
    /// <summary>
    /// 店舗リスト取得
    /// </summary>
    public async Task<IEnumerable<ShopRow>> SelectShops(string loginId)
    {
        var param = new { login_id = loginId };
        return await database.Select<ShopRow>(ShopSQL.SelectShops(), param);
    }

    /// <summary>
    /// 店舗リスト取得
    /// </summary>
    public async Task<IEnumerable<ItemRow>> SelectShopItems(string loginId, string shopId)
    {
        var param = new
        {
            login_id = loginId,
            shop_id = shopId
        };
        return await database.Select<ItemRow>(ShopSQL.SelectItems(), param);
    }

    /// <summary>
    /// 開放可能な店舗一覧を取得
    /// </summary>
    public async Task<IEnumerable<ShopRow>> ExistsUsableShop(string loginId)
    {
        var param = new { login_id = loginId };
        return await database.Select<ShopRow>(ShopSQL.ExistsUsableShop(), param);
    }

    /// <summary>
    /// 開放可能な店舗一覧を登録
    /// </summary>
    public async Task InsertUsableShop(string loginId, IEnumerable<ShopRow> shops)
    {
        foreach (ShopRow shop in shops)
        {
            var param = new
            {
                login_id = loginId,
                shop_id = shop.ShopId
            };
            await database.Execute(ShopSQL.InsertUsableStore(), param);
        }
    }

    public async Task Purchase(string loginId, string itemId)
    {
        var param = new
        {
            login_id = loginId,
            item_id  = itemId
        };
        await database.Execute(ShopSQL.Purchase(), param);
    }

}
