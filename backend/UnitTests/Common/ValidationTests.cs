using CSLib.Const;
using PrivateApi.Common._Filter;
using PrivateApi.Domain.DTO;
using System.ComponentModel.DataAnnotations;
using UnitTests.Helper;
using Xunit;

namespace UnitTests.Common;

public class ValidationTests
{
    [Theory(DisplayName = "整数項目で最小値と最大値を許容し、範囲外を拒否すること")]
    [InlineData(nameof(Validation.Hp), 0, 999)]
    [InlineData(nameof(Validation.Strength), 0, 255)]
    [InlineData(nameof(Validation.CodeValue), 0, 99)]
    [InlineData(nameof(Validation.BattleReportSerial), 1, 6)]
    public void Hp01(string name, int first, int last)
    {
        Func<int, int> validate = name switch
        {
            nameof(Validation.Hp) => Validation.Hp,
            nameof(Validation.Strength) => Validation.Strength,
            nameof(Validation.CodeValue) => Validation.CodeValue,
            nameof(Validation.BattleReportSerial) => Validation.BattleReportSerial,
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        };

        Assert.Equal(first, validate(first));
        Assert.Equal(last, validate(last));
        Assert.Throws<ValidationException>(() => validate(first - 1));
        Assert.Throws<ValidationException>(() => validate(last + 1));
    }

    [Fact(DisplayName = "金額・件数・分数で負数を拒否すること")]
    public void Amount01()
    {
        Assert.Equal(0, Validation.Amount(0));
        Assert.Equal(0, Validation.Count(0));
        Assert.Equal(0, Validation.Minute(0));
        Assert.Throws<ValidationException>(() => Validation.Amount(-1));
        Assert.Throws<ValidationException>(() => Validation.Count(-1));
        Assert.Throws<ValidationException>(() => Validation.Minute(-1));
    }

    [Theory(DisplayName = "割合は0から1までを許容すること")]
    [InlineData(-0.01, false)]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(1.01, false)]
    public void Rate01(double value, bool valid)
    {
        if (valid) Assert.Equal(value, Validation.Rate(value));
        else Assert.Throws<ValidationException>(() => Validation.Rate(value));
    }

    [Theory(DisplayName = "IDに小文字またはアンダースコアを含むこと")]
    [InlineData("item_one", true)]
    [InlineData("123", false)]
    [InlineData("ABC", false)]
    [InlineData("123a!", true)]
    public void Id01(string value, bool valid)
    {
        if (valid) Assert.Equal(value, Validation.Id(value));
        else Assert.Throws<ValidationException>(() => Validation.Id(value));
    }

    [Theory(DisplayName = "ログインIDの長さと使用可能な文字を検証すること")]
    [InlineData("a-1", false)]
    [InlineData("A-_1", true)]
    [InlineData("abcdefghijklmno", true)]
    [InlineData("abcdefghijklmnop", false)]
    [InlineData("ab!c", false)]
    public void LoginId01(string value, bool valid)
    {
        if (valid) Assert.Equal(value, Validation.LoginId(value));
        else Assert.Throws<ValidationException>(() => Validation.LoginId(value));
    }

    [Theory(DisplayName = "マイスキルIDは接頭辞と4桁の数字を要求すること")]
    [InlineData("myskill0001", true)]
    [InlineData("myskill001", false)]
    [InlineData("myskill00011", false)]
    [InlineData("xmyskill0001", false)]
    public void MySkillId01(string value, bool valid)
    {
        if (valid) Assert.Equal(value, Validation.MySkillId(value));
        else Assert.Throws<ValidationException>(() => Validation.MySkillId(value));
    }

    [Fact(DisplayName = "名称・省略名・表示名・パスワードの文字数を検証すること")]
    public void Name01()
    {
        Assert.Equal("", Validation.Name(""));
        Assert.Equal(30, Validation.Name(new string('名', 30)).Length);
        Assert.Throws<ValidationException>(() => Validation.Name(new string('名', 31)));
        Assert.Equal(5, Validation.ShortName("abcde").Length);
        Assert.Throws<ValidationException>(() => Validation.ShortName("abcdef"));
        Assert.Equal("名", Validation.DispName("名"));
        Assert.Throws<ValidationException>(() => Validation.DispName(""));
        Assert.Equal("abcd", Validation.LoginPass("abcd"));
        Assert.Throws<ValidationException>(() => Validation.LoginPass("abc"));
    }

    [Theory(DisplayName = "定義済みコードと暫定値のマイナス1を受け付けること")]
    [InlineData(nameof(Validation.ElementType), 0)]
    [InlineData(nameof(Validation.SkillType), 1)]
    [InlineData(nameof(Validation.StateType), 1)]
    [InlineData(nameof(Validation.TargetType), 1)]
    public void ElementType01(string name, int defined)
    {
        Func<int, int> validate = name switch
        {
            nameof(Validation.ElementType) => Validation.ElementType,
            nameof(Validation.SkillType) => Validation.SkillType,
            nameof(Validation.StateType) => Validation.StateType,
            nameof(Validation.TargetType) => Validation.TargetType,
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        };

        Assert.Equal(defined, validate(defined));
        Assert.Equal(-1, validate(-1));
        Assert.Throws<ValidationException>(() => validate(999));
    }

    [Fact(DisplayName = "未定義のモンスタータイプを拒否すること")]
    public void MonsterType01()
    {
        var known = CMonsterType.GetValues().First();
        Assert.Equal(known, Validation.MonsterType(known));
        Assert.Throws<ValidationException>(() => Validation.MonsterType("unknown_type"));
    }

    [Fact(DisplayName = "DTOの無効な値をセッターで拒否すること")]
    public void Hp02()
    {
        var monster = new MonsterDTO(TestMonsters.Create());
        var skill = TestSkills.CreateDto();
        var state = new StateDTO(TestStatus.CreatePoison());

        Assert.Throws<ValidationException>(() => monster.Hp = 1000);
        Assert.Throws<ValidationException>(() => skill.TargetType = 999);
        Assert.Throws<ValidationException>(() => state.CancelRate = 1.01);
        Assert.Equal(100, monster.Hp);
        Assert.Equal(CTarget.ENEMY_RANDOM.Value, skill.TargetType);
        Assert.Equal(0, state.CancelRate);
    }
}
