using CSLib.Lib;
using CSLib.Const;
using Domain.Battles.Status;

namespace WebApi.Private.Contracts
{
    public class StateDto
    {
        private string _codeId;
        private int _stateType;
        private string _name;
        private string _shortName;
        private double _cancelRate;

        public string CodeId 
        {
            get { return _codeId; }
            set { _codeId = Validation.Id(value); }
        }
      
        public int StateType 
        {
            get { return _stateType; }
            set { _stateType = Validation.StateType(value); }
        }
        
        public string Name 
        {
            get { return _name; }
            set { _name = Validation.Name(value); }
        }

        public string ShortName
        { 
            get { return _shortName; }
            set { _shortName = Validation.ShortName(value);}
        }

        public double CancelRate 
        {
            get { return _cancelRate; }
            set { _cancelRate = Validation.Rate(value); }
        }

        public bool Activate { get; set; }

        /// <summary>
        /// コンストラクタ
        /// デシリアライズのため必須
        /// </summary>
        public StateDto() { }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StateDto(IState model)
        {
            CodeId = CCodeType.STATE.Value;
            StateType = model.StateType;
            Name = model.Name;
            ShortName = model.ShortName;
            CancelRate = model.CancelRate;
            Activate = model.Activate;
        }
    }
}
