using CSLib.Database;
using PrivateApi.Domain.DTO;
using PrivateApi.Sql;

namespace PrivateApi.Service
{
    public class ShopService
    {
        private readonly IDatabase _posgre;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ShopService(IConfiguration configuration)
        {
            _posgre = new PostgreSQL(ConnectionString.Get(configuration));
        }

        public async Task<ItemRow> SelectItemOne(string itemId)
        {
            var param = new { item_id = itemId };
            var items = await _posgre.Select<ItemRow>(ShopSQL.SelectItemOne(), param);
            return items.Single();                                   
        }
        /// <summary>
        /// 店舗リスト取得
        /// </summary>
        public async Task<IEnumerable<ShopRow>> SelectShops(string loginId)
        {
            var param = new { login_id = loginId };
            return await _posgre.Select<ShopRow>(ShopSQL.SelectShops(), param);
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
            return await _posgre.Select<ItemRow>(ShopSQL.SelectItems(), param);
        }

        /// <summary>
        /// 開放可能な店舗一覧を取得
        /// </summary>
        public async Task<IEnumerable<ShopRow>> ExistsUsableShop(string loginId)
        {
            var param = new { login_id = loginId };
            return await _posgre.Select<ShopRow>(ShopSQL.ExistsUsableShop(), param);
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
                await _posgre.Execute(ShopSQL.InsertUsableStore(), param);
            }
        }

        public async Task Purchase(string loginId, string itemId)
        {
            var param = new
            {
                login_id = loginId,
                item_id  = itemId
            };
            await _posgre.Execute(ShopSQL.Purchase(), param);
        }

    }
}
