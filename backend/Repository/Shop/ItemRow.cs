namespace Repository.Shop
{
    /// <summary>
    /// コードパラメータ for DB
    /// </summary>
    public class ItemRow
    {

        public string ItemId { get; set; } = null!;

        public string ItemName { get; set; } = null!;

        public int ItemPrice { get; set; }

        public string Remarks { get; set; } = null!;
        public string ItemImage { get; set; } = null!;
        public bool IsPurchased { get; set; }
    }
}
