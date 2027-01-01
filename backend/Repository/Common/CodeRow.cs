using CSLib.Lib;

namespace Repository.Common
{
    /// <summary>
    /// コードパラメータ for DB
    /// </summary>
    public class CodeRow
    {
        private string _codeId = null!;
        private int _value;
        private string _name = null!;
        private string _shortName = null!;

        public string CodeId
        {
            get { return _codeId; }
            set { _codeId = Validation.Id(value); }
        }

        public int Value
        {
            get { return _value; }
            set { _value = Validation.CodeValue(value); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = Validation.Name(value); }
        }

        public string ShortName
        {
            get { return _shortName; }
            set { _shortName = Validation.ShortName(value); }
        }

        public string Param1 = null!;
        public int Param2;
        public double Param3;
        public string Remarks = null!;
    }
}
