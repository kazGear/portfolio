using CSLib.Const;
using CSLib.Lib;
using PrivateApi.Domain._GameSystem;
using PrivateApi.Domain._Monster._Skill;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._Factory
{
    /// <summary>
    /// スキル生成クラス
    /// </summary>
    public class SkillFactory
    {
        private IList<ISkill> _skills = [];
        private StateFactory _stateFactory;
        private readonly BattleSystem _battleSystem;
        private readonly IRandoms _randoms;
    
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SkillFactory(
            IEnumerable<CodeDTO> codeEntities,
            BattleSystem battleSystem,
            IRandoms randoms)
        {
            _skills = new List<ISkill>();
            _stateFactory = new StateFactory(codeEntities, randoms);
            _battleSystem = battleSystem;
            _randoms = randoms;
        }
        /// <summary>
        /// スキルを生成
        /// </summary>
        public IEnumerable<ISkill> Create(IEnumerable<SkillDTO> entities)
        {
            foreach (SkillDTO skill in entities)
            {
                CreateSkill(skill);
            }
            IEnumerable<ISkill> result = new List<ISkill>(_skills);
            _skills = [];
            
            return result;
        }
        /// <summary>
        /// 各種スキルを生成
        /// </summary>
        private void CreateSkill(SkillDTO skill)
        {
            if (skill.StateType != CStateType.NONE.Value)
                // 状態スキル
                CreateStateSkill(skill);

            else if (skill.SkillType == CSkillType.HEAL.Value)
                // 回復スキル
                CreateHealSkill(skill);

            else if (skill.SkillType == CSkillType.ATTACK_RATE.Value)
                // 割合ダメージスキル
                CreateRateAttackSkill(skill);

            else if (skill.SkillType == CSkillType.DEAD.Value)
                // 即死攻撃スキル
                CreateDeadSkill(skill);

            else if (skill.SkillType == CSkillType.NOT_MOVE.Value)
                // 行動しないスキル
                CreateNotMoveSkill(skill);

            else if (   skill.TargetType == CTarget.ENEMY_RANDOM.Value
                     || skill.TargetType == CTarget.ENEMY_ALL.Value
                     || skill.TargetType == CTarget.ENEMY_RANDOM_OR_ALL.Value)
                // 攻撃スキル
                CreateDamageSkill(skill);

            else
                throw new Exception($"{skill.SkillName}: スキルがどのタイプにも属していません。");
        }
        /// <summary>
        /// 攻撃スキル生成
        /// </summary>
        private void CreateDamageSkill(SkillDTO skill)
        {
            ISkill result = new DamageSkill(skill, _battleSystem, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 状態スキルを生成
        /// </summary>
        private void CreateStateSkill(SkillDTO skill)
        {
            ISkill result = new StateSkill(
                skill, _stateFactory.Create(skill.StateType), _battleSystem, _randoms);
            // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 回復スキルを生成
        /// </summary>
        private void CreateHealSkill(SkillDTO skill)
        {
            ISkill result = new HealSkill(skill, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 無害なスキルを生成
        /// </summary>
        private void CreateNotMoveSkill(SkillDTO skill)
        {
            ISkill result = new NoMoveSkill(skill, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 割合ダメージスキルを生成
        /// </summary>
        private void CreateRateAttackSkill(SkillDTO skill)
        {
            ISkill result = new RateDamageSkill(skill, _battleSystem, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 即死スキルを生成
        /// </summary>
        private void CreateDeadSkill(SkillDTO skill)
        {
            ISkill result = new DeadSkill(skill, _battleSystem, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
    }
}
