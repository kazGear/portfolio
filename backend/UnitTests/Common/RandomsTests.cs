using CSLib.Lib;
using Xunit;

namespace UnitTests.Common
{
    public class RandomsTests
    {
        private const int SampleCount = 1000;
        private readonly Randoms _randoms = new Randoms();

        [Fact(DisplayName = "RandomInt：指定範囲内の整数が返り、上限値を含まないこと")]
        public void Int01()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                int actual = _randoms.Int(1, 10);

                Assert.InRange(actual, 1, 9);
            }
        }

        [Fact(DisplayName = "RandomInt：負数のみの範囲を指定できること")]
        public void Int02()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                int actual = _randoms.Int(-10, -1);

                Assert.InRange(actual, -10, -2);
            }
        }

        [Fact(DisplayName = "RandomInt：0をまたぐ範囲を指定できること")]
        public void Int03()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                int actual = _randoms.Int(-10, 10);

                Assert.InRange(actual, -10, 9);
            }
        }

        [Fact(DisplayName = "RandomInt：上限と下限の差が1の場合、下限値が返ること")]
        public void Int04()
        {
            int actual = _randoms.Int(5, 6);

            Assert.Equal(5, actual);
        }

        [Fact(DisplayName = "RandomInt：上限と下限が同じ場合、指定値が返ること")]
        public void Int05()
        {
            int actual = _randoms.Int(5, 5);

            Assert.Equal(5, actual);
        }

        [Fact(DisplayName = "RandomInt：上限が下限を下回る場合、例外が発生すること")]
        public void Int06()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _randoms.Int(10, 1));
        }

        [Fact(DisplayName = "RandomDouble：指定範囲内の小数が返り、上限値を含まないこと")]
        public void Double01()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                double actual = _randoms.Double(1.25, 5.75);

                Assert.InRange(actual, 1.25, 5.75);
                Assert.True(actual < 5.75);
            }
        }

        [Fact(DisplayName = "RandomDouble：負数のみの範囲を指定できること")]
        public void Double02()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                double actual = _randoms.Double(-5.75, -1.25);

                Assert.InRange(actual, -5.75, -1.25);
                Assert.True(actual < -1.25);
            }
        }

        [Fact(DisplayName = "RandomDouble：0をまたぐ範囲を指定できること")]
        public void Double03()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                double actual = _randoms.Double(-5.5, 5.5);

                Assert.InRange(actual, -5.5, 5.5);
                Assert.True(actual < 5.5);
            }
        }

        [Fact(DisplayName = "RandomDouble：上限と下限が同じ場合、指定値が返ること")]
        public void Double04()
        {
            double actual = _randoms.Double(2.5, 2.5);

            Assert.Equal(2.5, actual);
        }

        [Fact(DisplayName = "RandomChangeInt：指定した変動率の範囲内に収まること")]
        public void ChangeInt01()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                int actual = _randoms.ChangeInt(100, 0.2);

                Assert.InRange(actual, 80, 120);
            }
        }

        [Fact(DisplayName = "RandomChangeInt：変動率が0の場合、対象値が変化しないこと")]
        public void ChangeInt02()
        {
            int actual = _randoms.ChangeInt(100, 0.0);

            Assert.Equal(100, actual);
        }

        [Fact(DisplayName = "RandomChangeInt：変動率が1の場合、100%の増減範囲内に収まること")]
        public void ChangeInt03()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                int actual = _randoms.ChangeInt(100, 1.0);

                Assert.InRange(actual, 0, 200);
            }
        }

        [Fact(DisplayName = "RandomChangeInt：変動対象値が0の場合、0が返ること")]
        public void ChangeInt04()
        {
            int actual = _randoms.ChangeInt(0, 0.2);

            Assert.Equal(0, actual);
        }

        [Fact(DisplayName = "RandomChangeInt：負数の対象値も指定した変動率の範囲内に収まること")]
        public void ChangeInt05()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                int actual = _randoms.ChangeInt(-100, 0.2);

                Assert.InRange(actual, -120, -80);
            }
        }

        [Fact(DisplayName = "RandomChangeInt：変動量が1未満の場合、対象値が変化しないこと")]
        public void ChangeInt06()
        {
            for (int i = 0; i < SampleCount; i++)
            {
                int actual = _randoms.ChangeInt(1, 0.5);

                Assert.Equal(1, actual);
            }
        }

        [Fact(DisplayName = "RandomChangeInt：変動率が負数の場合、例外が発生すること")]
        public void ChangeInt07()
        {
            Assert.ThrowsAny<ArgumentException>(() => _randoms.ChangeInt(100, -0.1));
        }

        [Fact(DisplayName = "RandomChangeInt：変動率が1をわずかに超える場合、例外が発生すること")]
        public void ChangeInt08()
        {
            Assert.ThrowsAny<ArgumentException>(() => _randoms.ChangeInt(100, 1.005));
        }

        [Fact(DisplayName = "RandomChangeInt：変動率が1.01の場合、例外が発生すること")]
        public void ChangeInt09()
        {
            Assert.ThrowsAny<ArgumentException>(() => _randoms.ChangeInt(100, 1.01));
        }

        [Fact(DisplayName = "RandomChangeInt：変動率がNaNの場合、例外が発生すること")]
        public void ChangeInt10()
        {
            Assert.ThrowsAny<ArgumentException>(() => _randoms.ChangeInt(100, double.NaN));
        }

        [Fact(DisplayName = "RandomChangeInt：変動率が正の無限大の場合、例外が発生すること")]
        public void ChangeInt11()
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                _randoms.ChangeInt(100, double.PositiveInfinity));
        }
    }
}
