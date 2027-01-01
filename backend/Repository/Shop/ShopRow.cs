using CSLib.Lib;

namespace Repository.Shop
{
    /// <summary>
    /// コードパラメータ for DB
    /// </summary>
    public class ShopRow
    {
        private string _shopId = null!;
        private string _shopName = null!;

        public string ShopId
        { 
            get { return _shopId; }
            set { _shopId = Validation.Id(value); }
        }

        public string ShopName
        {
            get { return _shopName; }
            set { _shopName = Validation.Name(value); }
        }

        public int WinMoneyUntilCanUse { get; set; }
    }
}
