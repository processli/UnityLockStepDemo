using System;
using Lockstep;
using Xunit;

namespace LockStepFrameWork.Tests
{
    /// <summary>
    /// Tests for the fixed-point math library (Lockstep.FixedMath). Fixed-point
    /// numbers are represented as <c>long</c> values shifted left by
    /// <see cref="FixedMath.SHIFT_AMOUNT"/> (16) bits, so 1.0 == 65536.
    /// </summary>
    public class FixedMathTests
    {
        [Fact]
        public void Constants_HaveExpectedValues()
        {
            Assert.Equal(16, FixedMath.SHIFT_AMOUNT);
            Assert.Equal(65536L, FixedMath.One);
            Assert.Equal(32768L, FixedMath.Half);
            Assert.Equal(FixedMath.Pi * 2, FixedMath.TwoPi);
            Assert.Equal(3.14159, FixedMath.Pi.ToDouble(), 2);
        }

        [Theory]
        [InlineData(0, 0L)]
        [InlineData(1, 65536L)]
        [InlineData(5, 327680L)]
        [InlineData(-3, -196608L)]
        public void Create_FromInteger_ShiftsLeft(long integer, long expected)
        {
            Assert.Equal(expected, FixedMath.Create(integer));
        }

        [Fact]
        public void Create_FromFraction_Divides()
        {
            // 1/2 == 0.5 == Half
            Assert.Equal(FixedMath.Half, FixedMath.Create(1L, 2L));
            // 3/4 == 0.75
            Assert.Equal(FixedMath.One * 3 / 4, FixedMath.Create(3L, 4L));
        }

        [Fact]
        public void Create_FromDouble_Truncates()
        {
            Assert.Equal(FixedMath.Half, FixedMath.Create(0.5));
            Assert.Equal(FixedMath.One + FixedMath.Half, FixedMath.Create(1.5));
        }

        [Fact]
        public void AddAndSub_AreInverse()
        {
            long a = FixedMath.Create(7);
            long b = FixedMath.Create(4);
            Assert.Equal(FixedMath.Create(11), a.Add(b));
            Assert.Equal(FixedMath.Create(3), a.Sub(b));
            Assert.Equal(a, a.Add(b).Sub(b));
        }

        [Fact]
        public void Mul_MultipliesInFixedPoint()
        {
            Assert.Equal(FixedMath.Create(6), FixedMath.Create(2).Mul(FixedMath.Create(3)));
            // 0.5 * 0.5 == 0.25
            Assert.Equal(FixedMath.One / 4, FixedMath.Half.Mul(FixedMath.Half));
        }

        [Fact]
        public void Mul_ByInteger_ScalesRaw()
        {
            Assert.Equal(FixedMath.Create(6), FixedMath.Create(2).Mul(3));
        }

        [Fact]
        public void Div_DividesInFixedPoint()
        {
            Assert.Equal(FixedMath.Create(3), FixedMath.Create(6).Div(FixedMath.Create(2)));
            // 1 / 2 == 0.5
            Assert.Equal(FixedMath.Half, FixedMath.One.Div(FixedMath.Create(2)));
        }

        [Fact]
        public void Sqrt_ReturnsFixedPointRoot()
        {
            Assert.Equal(0L, FixedMath.Sqrt(0));
            Assert.Equal(FixedMath.Create(3), FixedMath.Sqrt(FixedMath.Create(9)));
            Assert.Equal(FixedMath.Create(4), FixedMath.Sqrt(FixedMath.Create(16)));
        }

        [Theory]
        [InlineData(5, 5)]
        [InlineData(-5, 5)]
        [InlineData(0, 0)]
        public void Abs_ReturnsMagnitude(long input, long expectedInt)
        {
            Assert.Equal(FixedMath.Create(expectedInt), FixedMath.Create(input).Abs());
        }

        [Fact]
        public void AbsMoreThan_AndAbsLessThan()
        {
            Assert.True(FixedMath.Create(-5).AbsMoreThan(FixedMath.Create(3)));
            Assert.False(FixedMath.Create(-2).AbsMoreThan(FixedMath.Create(3)));
            Assert.True(FixedMath.Create(-2).AbsLessThan(FixedMath.Create(3)));
            Assert.False(FixedMath.Create(-5).AbsLessThan(FixedMath.Create(3)));
        }

        [Theory]
        [InlineData(5, 1)]
        [InlineData(0, 0)]
        [InlineData(-5, -1)]
        public void Sign_ReturnsExpected(long input, int expected)
        {
            Assert.Equal(expected, FixedMath.Create(input).Sign());
        }

        [Fact]
        public void Floor_Ceil_Truncate_Round()
        {
            Assert.Equal(FixedMath.Create(2), FixedMath.Floor(FixedMath.Create(2.9)));
            Assert.Equal(FixedMath.Create(3), FixedMath.Ceil(FixedMath.Create(2.1)));
            Assert.Equal(FixedMath.Create(2), FixedMath.Truncate(FixedMath.Create(2.9)));
            Assert.Equal(FixedMath.Create(3), FixedMath.Round(FixedMath.Create(2.6)));
            Assert.Equal(FixedMath.Create(2), FixedMath.Round(FixedMath.Create(2.4)));
        }

        [Fact]
        public void ToInt_And_ToDouble_Roundtrip()
        {
            Assert.Equal(7, FixedMath.Create(7).ToInt());
            Assert.Equal(3.5, FixedMath.Create(3.5).ToDouble(), 3);
            Assert.Equal(2.25f, FixedMath.Create(2.25).ToFloat(), 3);
        }

        [Fact]
        public void RoundToInt_And_CeilToInt()
        {
            Assert.Equal(3, FixedMath.Create(2.6).RoundToInt());
            Assert.Equal(2, FixedMath.Create(2.4).RoundToInt());
            Assert.Equal(3, FixedMath.Create(2.1).CeilToInt());
        }

        [Fact]
        public void MinMax_TwoArg()
        {
            Assert.Equal(FixedMath.Create(2), FixedMath.Create(2).Min(FixedMath.Create(5)));
            Assert.Equal(FixedMath.Create(5), FixedMath.Create(2).Max(FixedMath.Create(5)));
        }

        [Fact]
        public void MinMax_FourArg()
        {
            long a = FixedMath.Create(3);
            long b = FixedMath.Create(1);
            long c = FixedMath.Create(9);
            long d = FixedMath.Create(4);
            Assert.Equal(FixedMath.Create(1), FixedMath.Min(a, b, c, d));
            Assert.Equal(FixedMath.Create(9), FixedMath.Max(a, b, c, d));
        }

        [Fact]
        public void Clamp_ClampsToRange()
        {
            long min = FixedMath.Create(0);
            long max = FixedMath.Create(3);
            Assert.Equal(max, FixedMath.Create(5).Clamp(min, max));
            Assert.Equal(min, FixedMath.Create(-1).Clamp(min, max));
            Assert.Equal(FixedMath.Create(2), FixedMath.Create(2).Clamp(min, max));
        }

        [Fact]
        public void ClampOne_ClampsToUnitRange()
        {
            Assert.Equal(FixedMath.One, FixedMath.Create(2).ClampOne());
            Assert.Equal(-FixedMath.One, FixedMath.Create(-2).ClampOne());
            Assert.Equal(FixedMath.Half, FixedMath.Half.ClampOne());
        }

        [Fact]
        public void Lerp_Interpolates()
        {
            long from = FixedMath.Create(0);
            long to = FixedMath.Create(10);
            Assert.Equal(from, FixedMath.Lerp(from, to, 0));
            Assert.Equal(to, FixedMath.Lerp(from, to, FixedMath.One));
            Assert.Equal(FixedMath.Create(5), FixedMath.Lerp(from, to, FixedMath.Half));
            // t above One clamps to 'to', below 0 clamps to 'from'
            Assert.Equal(to, FixedMath.Lerp(from, to, FixedMath.Create(2)));
            Assert.Equal(from, FixedMath.Lerp(from, to, FixedMath.Create(-1)));
        }

        [Fact]
        public void MoveTowards_StepsAndClamps()
        {
            Assert.Equal(FixedMath.Create(3), FixedMath.MoveTowards(FixedMath.Create(0), FixedMath.Create(10), FixedMath.Create(3)));
            // Overshoot is clamped to target.
            Assert.Equal(FixedMath.Create(2), FixedMath.MoveTowards(FixedMath.Create(0), FixedMath.Create(2), FixedMath.Create(5)));
            Assert.Equal(FixedMath.Create(2), FixedMath.MoveTowards(FixedMath.Create(10), FixedMath.Create(2), FixedMath.Create(20)));
            // Equal from/to stays put.
            Assert.Equal(FixedMath.Create(4), FixedMath.MoveTowards(FixedMath.Create(4), FixedMath.Create(4), FixedMath.Create(1)));
        }

        [Fact]
        public void TryParse_Whole()
        {
            long result;
            Assert.True(FixedMath.TryParse("3", out result));
            Assert.Equal(FixedMath.Create(3), result);
        }

        [Fact]
        public void TryParse_Fraction()
        {
            long result;
            Assert.True(FixedMath.TryParse("2.5", out result));
            Assert.Equal(FixedMath.Create(2.5), result);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("1.2.3")]
        public void TryParse_Invalid_ReturnsFalse(string input)
        {
            long result;
            Assert.False(FixedMath.TryParse(input, out result));
            Assert.Equal(0L, result);
        }

        [Fact]
        public void Trig_Deg2Rad_And_Rad2Deg()
        {
            long rad = FixedMath.Trig.Deg2Rad(FixedMath.Create(180));
            Assert.Equal(Math.PI, rad.ToDouble(), 2);

            long deg = FixedMath.Trig.Rad2Deg(FixedMath.Pi);
            Assert.Equal(180.0, deg.ToDouble(), 1);
        }

        [Fact]
        public void Trig_Sin()
        {
            Assert.Equal(0L, FixedMath.Trig.Sin(0));
            Assert.Equal(0.5, FixedMath.Trig.Sin(FixedMath.Pi / 6).ToDouble(), 2);
            Assert.Equal(1.0, FixedMath.Trig.Sin(FixedMath.Pi / 2).ToDouble(), 1);
        }

        [Fact]
        public void Trig_Cos()
        {
            Assert.Equal(1.0, FixedMath.Trig.Cos(0).ToDouble(), 1);
        }
    }
}
