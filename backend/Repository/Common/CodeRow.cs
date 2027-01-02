namespace Repository.Common
{
    /// <summary>
    /// コードパラメータ for DB
    /// </summary>
    public class CodeRow
    {

        public string CodeId { get; set; } = null!;

        public int Value { get; set; }

        public string Name { get; set; } = null!;

        public string ShortName { get; set; } = null!;

        public string Param1 = null!;
        public int Param2;
        public double Param3;
        public string Remarks = null!;
    }
}
