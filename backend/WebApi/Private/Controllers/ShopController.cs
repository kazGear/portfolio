using Repository.User;
using Repository.Shop;
using Microsoft.AspNetCore.Mvc;
using WebApi.Private.Services;
using CSLib.Lib;
using WebApi.Private.Contracts;
using System.Transactions;

namespace WebApi.Private.Controllers
{
    [ApiController]
    public class ShopController : ControllerBase
    {
        private readonly ShopRepository _repository;
        private readonly UserService _userService;

        public ShopController(ShopRepository repository, UserService userService)
        {
            _repository = repository;
            _userService = userService;
        }

        [HttpPost("api/shop/itemInfo")]
        public async Task<IActionResult> SelectItemInfo([FromBody] string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return StatusCode(HttpStatus.BadRequest);

            ItemRow item = await _repository.SelectItemOne(itemId);
            return StatusCode(HttpStatus.OK, item);
        }

        /// <summary>
        /// 初期処理
        /// </summary>
        [HttpPost("api/shop/init")]
        public async Task<IActionResult> Init([FromBody] string? loginId)
        {
            if (string.IsNullOrEmpty(loginId)) return StatusCode(HttpStatus.BadRequest);
  
            // ショップリストを取得
            IEnumerable<ShopRow> shops = await _repository.SelectShops(loginId);
            return StatusCode(HttpStatus.OK, shops);
        }

        //
        /// <summary>
        /// 初期処理
        /// </summary>
        [HttpPost("api/shop/items")]
        public async Task<IActionResult> SelectShopItem([FromBody] ShopItemReq req)
        {
            if (req.selectedShop == null)
                return StatusCode(HttpStatus.OK, new List<string>());

            // アイテムリストを取得
            IEnumerable<ItemRow> shops = await _repository.SelectShopItems(req.loginId, req.selectedShop);
            return StatusCode(HttpStatus.OK, shops);
        }

        [HttpPut("api/shop/purchase")]
        public async Task<IActionResult> InsertMyItem([FromBody] MyItemReq req)
        {
            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                // クレンジング
                string loginId = req.loginId.Trim();
                string itemId  = req.itemId.Trim();

                // 残金取得
                UserRow? user = await _userService.SelectUserOne(loginId);
                int cash      = user.Cash;

                // 購入品取得
                ItemRow item = await _repository.SelectItemOne(itemId);

                if (cash < item.ItemPrice)
                {
                    return StatusCode(HttpStatus.InternalServerError, Message.Create("資金が不足しています。"));
                }

                // 各種登録
                await _repository.Purchase(loginId, itemId);
                await _userService.Purchase(loginId, (cash - item.ItemPrice));

                transaction.Complete();
                return StatusCode(HttpStatus.OK);
            }
        }
    }
}
