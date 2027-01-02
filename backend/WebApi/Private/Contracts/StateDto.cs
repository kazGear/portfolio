using CSLib.Const;
using Domain.Battles.Status;

namespace WebApi.Private.Contracts
{
    public class StateDto
    {

        public string CodeId { get; set; } = null!;
      
        public int StateType { get; set; }
        
        public string Name { get; set; } = null!;

        public string ShortName { get; set; } = null!;

        public double CancelRate { get; set; }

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
