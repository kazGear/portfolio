using CSLib.Const;
using CSLib.Lib;
using Domain.Battles;
using Domain.Battles.Skills;
using Domain.Battles.Status;

namespace Domain.Battles.Factories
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
            IEnumerable<StatusCodeDefinition> codeEntities,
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
        public IEnumerable<ISkill> Create(IEnumerable<SkillDefinition> entities)
        {
            foreach (SkillDefinition skill in entities)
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
        private void CreateSkill(SkillDefinition skill)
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
        private void CreateDamageSkill(SkillDefinition skill)
        {
            ISkill result = new DamageSkill(skill, _battleSystem, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 状態スキルを生成
        /// </summary>
        private void CreateStateSkill(SkillDefinition skill)
        {
            ISkill result = new StateSkill(
                skill, _stateFactory.Create(skill.StateType), _battleSystem, _randoms);
            // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 回復スキルを生成
        /// </summary>
        private void CreateHealSkill(SkillDefinition skill)
        {
            ISkill result = new HealSkill(skill, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 無害なスキルを生成
        /// </summary>
        private void CreateNotMoveSkill(SkillDefinition skill)
        {
            ISkill result = new NoMoveSkill(skill, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 割合ダメージスキルを生成
        /// </summary>
        private void CreateRateAttackSkill(SkillDefinition skill)
        {
            ISkill result = new RateDamageSkill(skill, _battleSystem, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
        /// <summary>
        /// 即死スキルを生成
        /// </summary>
        private void CreateDeadSkill(SkillDefinition skill)
        {
            ISkill result = new DeadSkill(skill, _battleSystem, _randoms); // TODO エフェクト画像のファイルパス
            _skills.Add(result);
        }
    }
}
