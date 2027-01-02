namespace Repository.Shop
{
    /// <summary>
    /// コードパラメータ for DB
    /// </summary>
    public class ShopRow
    {

        public string ShopId { get; set; } = null!;

        public string ShopName { get; set; } = null!;

        public int WinMoneyUntilCanUse { get; set; }
    }
}
