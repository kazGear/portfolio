using CSLib.Const;
using CSLib.Lib;
using Domain.Battle.Log;
using Domain.Battle;
using Domain.Battle.Skill;
using Domain.Battle.Status;

namespace Domain.Battle.Monster
{
    /// <summary>
    /// モンスタークラス
    /// </summary>
    public class Monster : IMonster
    {
        private static readonly string TARGET_NONE = string.Empty;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public Monster(
            MonsterDefinition definition,
            IEnumerable<ISkill> skills,
            IEnumerable<IState> status,
            BattleSystem battleSystem,
            IRandoms randoms)
                : base(definition, skills, status, battleSystem, randoms)
        {
            base._randoms = randoms;
        }


        public override ISkill SelectSkill()
        {
            IList<ISkill> skills = new List<ISkill>(_skills);

            // ランダムにスキル選択
            int randomSkillIndex = base._randoms.Int(0, skills.Count());
            ISkill skill = skills[randomSkillIndex];
            return skill;
        }

        protected override void AttackMove(
            IEnumerable<IMonster> monsters,
            ISkill skill,
            ILog<BattleMetaData> logger)
        {
            string attackMessage = $"{MonsterName}は {skill.SkillName} を放った！";

            // 無害な攻撃のメッセージ
            if (skill.SkillType == CSkillType.NOT_MOVE.Value)
                attackMessage = $"{MonsterName}は {skill.SkillName} ...";

            logger.Logging(new BattleMetaData(TARGET_NONE, attackMessage + "\n"));

            skill.Use(monsters, this, logger);
        }

        protected override void PositiveMove(
            IEnumerable<IMonster> monsters,
            ISkill skill,
            ILog<BattleMetaData> logger)
        {
            string attackMessage = $"{MonsterName}は {skill.SkillName} を放った！";
            logger.Logging(new BattleMetaData(MonsterId, attackMessage + "\n"));
            skill.Use([this], this, logger);
        }
    }
}
