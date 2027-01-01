using Repository.Common;
using Repository.Battle;
using Domain.Battles;
using Domain.Battles.Monsters;
using Domain.Battles.Skills;
using Domain.Battles.Status;
using WebApi.Private.Contracts;

namespace WebApi.Private.Battles;

public static class BattleModelMapper
{
    /// <summary>
    /// モンスターとスキルのマッピング（DTO）
    /// </summary>
    public static IEnumerable<MonsterDto> MappingToMonsterDto(
        IEnumerable<MonsterDto> monstersDTO,
        IEnumerable<SkillRow> skillsDTO,
        IEnumerable<MonsterSkillRow> monsterSkillsDTO)
    {
        IList<MonsterDto> result = [];

        foreach (MonsterDto monster in monstersDTO)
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

    public static MonsterDto ToDto(MonsterSetup monster)
    {
        return new MonsterDto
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
            BetScore = monster.BetScore
        };
    }

    public static MonsterSetup ToSetup(this MonsterDto monster) => new(
        monster.MonsterId, monster.MonsterName, monster.MonsterType, monster.Hp, monster.MaxHp,
        monster.Attack, monster.DefaultAttack, monster.Speed, monster.Dodge, monster.DefaultDodge,
        monster.Week, monster.Skills.Select(ToDefinition), monster.Status.Select(ToDefinition));

    public static SkillDefinition ToDefinition(this SkillRow skill) => new(
        skill.SkillId, skill.SkillName, skill.SkillType, skill.Attack, skill.ElementType,
        skill.StateType, skill.TargetType, skill.Weight, skill.DefaultCritical, skill.Critical,
        skill.HitRate, skill.EffectTime);

    public static StatusDefinition ToDefinition(this StateDto status) => new(
        status.Name, status.ShortName, status.StateType, status.CancelRate, status.Activate);

    public static StatusCodeDefinition ToStatusCode(this CodeRow code) => new(
        code.Value, code.Name, code.ShortName, code.Param3);

    public static IEnumerable<MonsterDto> ConvertToDto(IEnumerable<IMonster> monsters)
    {
        IList<MonsterDto> result = [];

        foreach (IMonster monster in monsters)
        {
            List<SkillRow> skills = monster.CurrentSkills()
                .Select(skill => new SkillRow(skill)).ToList();
            List<StateDto> status = monster.CurrentStatus()
                .Select(state => new StateDto(state)).ToList();

            result.Add(new MonsterDto(monster) { Skills = skills, Status = status });
        }

        return result;
    }

    public static void SetBetRates(IEnumerable<MonsterDto> monsters)
    {
        double[] rates = BattleSystem.CalcBetRates(monsters.Select(monster => monster.BetScore));
        int index = 0;

        foreach (MonsterDto monster in monsters)
        {
            monster.BetRate = rates[index];
            index++;
        }
    }
}
