using CSLib.Lib;
using PrivateApi.Domain._Monster;
using PrivateApi.Domain._Monster._State;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Domain._GameSystem
{
    /// <summary>
    /// 戦闘システムクラス
    /// </summary>
    public class BattleSystem
    {
        private readonly IRandoms _randoms;

        public BattleSystem(IRandoms randoms)
        {
            _randoms = randoms;
        }

        /// <summary>
        /// 敵を選択する
        /// </summary>
        public IMonster SelectOneEnemy(IEnumerable<IMonster> monsters)
        {
            IEnumerable<IMonster> enemies = monsters.Where(e => e.Hp > 0);

            int enemyIndex = _randoms.Int(0, enemies.Count());
            return enemies.ElementAt(enemyIndex);
        }

        /// <summary>
        /// 戦闘モンスターをランダムに選出する
        /// </summary>
        public IEnumerable<T> MonsterSelector<T>(IEnumerable<T> monsters, int needAmount)
        {
            if (monsters.Count() < 2) throw new Exception("バトルは２体以上必要です。");
            if (monsters.Count() < needAmount) throw new Exception("要求数は、モンスター数以下にする必要があります。");

            IList<T> result = [];
            IList<int> usedMonsterId = [];

            // 必要数のモンスタを用意
            for (int i = 0; i < needAmount; i++)
            {
                int monsterId = _randoms.Int(0, monsters.Count());

                // 同じモンスターは選べない
                while (usedMonsterId.Contains(monsterId))
                    // ランダムに選出
                    monsterId = _randoms.Int(0, monsters.Count());

                usedMonsterId.Add(monsterId);

                T monster = monsters.ElementAt(monsterId);
                result.Add(monster);
            }
            return result;
        }

        /// <summary>
        /// 行動順を決定する
        /// </summary>
        public IEnumerable<IMonster> ActionOrder(IEnumerable<IMonster> monsters)
        {
            // スピードを乱数調整した上で順番決め
            IList<IMonster> result =
                monsters.Where(e => e.Hp > 0)
                        .OrderByDescending(
                            e => _randoms.ChangeInt(e.Speed, 0.4))
                        .ToList();

            return result;
        }
        /// <summary>
        /// 状態異常が解除されたか判定する
        /// true: 解除・無効, false: 続行・有効
        /// </summary>
        public bool StateIsDisabled(IState state)
        {
            bool result = false;
            double randomNumber = _randoms.Double(0.0, 1.0);

            if (randomNumber < state.CancelRate) result = true;
            return result;
        }

        /// <summary>
        /// 賭け金レートを算出
        /// </summary>
        /// <param name="monsters"></param>
        public static void CalcBetRate(IEnumerable<MonsterDTO> monsters)
        {
            int monsterCount = monsters.Count() - 1; // モンスター数が多いほど倍率UP
            double maxScore = monsters.Max(e => e.BetScore);

            foreach (MonsterDTO monster in monsters)
            {
                if (maxScore == monster.BetScore)
                {
                    monster.BetRate = double.Parse(
                        (maxScore / monster.BetScore * monsterCount * 1.15).ToString("F2")
                        );
                }
                else
                {
                    monster.BetRate = double.Parse(
                        (maxScore / monster.BetScore * monsterCount).ToString("F2")
                        );
                }
            }
        }
    }
}
