using CSLib.Lib;

namespace Repository.Shop
{
    /// <summary>
    /// コードパラメータ for DB
    /// </summary>
    public class ItemRow
    {
        private string _itemId = null!;
        private string _itemName = null!;
        private int _itemPrice;

        public string ItemId
        {
            get {  return _itemId; }
            set { _itemId = Validation.Id(value); }
        }

        public string ItemName
        {
            get { return _itemName; }
            set { _itemName = Validation.Name(value); }
        }

        public int ItemPrice
        {
            get { return _itemPrice; }
            set { _itemPrice = Validation.Amount(value); }
        }

        public string Remarks { get; set; } = null!;
        public string ItemImage { get; set; } = null!;
        public bool IsPurchased { get; set; }
    }
}
