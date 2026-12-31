using Domain.Battle;
using Domain.Battle.Monster;
using Domain.Battle.Skill;
using Domain.Battle.Status;
using PrivateApi.Domain._Monster;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Battle;

public static class BattleModelMapper
{
    /// <summary>
    /// モンスターとスキルのマッピング（DTO）
    /// </summary>
    public static IEnumerable<MonsterDTO> MappingToMonsterDTO(
        IEnumerable<MonsterDTO> monstersDTO,
        IEnumerable<SkillRow> skillsDTO,
        IEnumerable<MonsterSkillRow> monsterSkillsDTO)
    {
        IList<MonsterDTO> result = [];

        foreach (MonsterDTO monster in monstersDTO)
        {
            // モンスターのスキル対応表を取得
            IEnumerable<MonsterSkillRow> skillMap =
                monsterSkillsDTO.Where(e => e.MonsterId == monster.MonsterId);

            IList<SkillRow> bindSkills = [];

            foreach (MonsterSkillRow ms in skillMap)
            {
                // 対応表を元にスキルを設定
                SkillRow skill = skillsDTO.Where(e => e.SkillId == ms.SkillId).Single();
                bindSkills.Add(skill);
            }

            // スキルを持ったモンスター
            monster.Skills = bindSkills;
            monster.Status = []; // 初期値は状態なし
            result.Add(monster);
        }

        return result;
    }

    public static MonsterDTO ToDTO(BattleMonsterCandidate candidate)
    {
        MonsterDefinition monster = candidate.Monster;

        return new MonsterDTO
        {
            MonsterId = monster.MonsterId,
            MonsterName = monster.MonsterName,
            MonsterType = monster.MonsterType,
            Hp = monster.Hp,
            MaxHp = monster.MaxHp,
            Attack = monster.Attack,
            DefaultAttack = monster.DefaultAttack,
            Speed = monster.Speed,
            DefaultSpeed = monster.Speed,
            Dodge = monster.Dodge,
            DefaultDodge = monster.DefaultDodge,
            Week = monster.Week,
            BetScore = candidate.BetScore
        };
    }

    public static MonsterDefinition ToDefinition(this MonsterDTO monster) => new(
        monster.MonsterId, monster.MonsterName, monster.MonsterType, monster.Hp, monster.MaxHp,
        monster.Attack, monster.DefaultAttack, monster.Speed, monster.Dodge, monster.DefaultDodge,
        monster.Week, monster.Skills.Select(ToDefinition), monster.Status.Select(ToDefinition));

    public static SkillDefinition ToDefinition(this SkillRow skill) => new(
        skill.SkillId, skill.SkillName, skill.SkillType, skill.Attack, skill.ElementType,
        skill.StateType, skill.TargetType, skill.Weight, skill.DefaultCritical, skill.Critical,
        skill.HitRate, skill.EffectTime);

    public static StatusDefinition ToDefinition(this StateDTO status) => new(
        status.Name, status.ShortName, status.StateType, status.CancelRate, status.Activate);

    public static StatusCodeDefinition ToStatusCode(this CodeRow code) => new(
        code.Value, code.Name, code.ShortName, code.Param3);

    public static IEnumerable<MonsterDTO> ConvertToDTO(IEnumerable<IMonster> monsters)
    {
        IList<MonsterDTO> result = [];

        foreach (IMonster monster in monsters)
        {
            List<SkillRow> skills = monster.CurrentSkills()
                .Select(skill => new SkillRow(skill)).ToList();
            List<StateDTO> status = monster.CurrentStatus()
                .Select(state => new StateDTO(state)).ToList();

            result.Add(new MonsterDTO(monster) { Skills = skills, Status = status });
        }

        return result;
    }

    public static void SetBetRates(IEnumerable<MonsterDTO> monsters)
    {
        double[] rates = BattleSystem.CalcBetRates(monsters.Select(monster => monster.BetScore));
        int index = 0;

        foreach (MonsterDTO monster in monsters)
        {
            monster.BetRate = rates[index];
            index++;
        }
    }
}
