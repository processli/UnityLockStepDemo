using FastCollections;
using Xunit;

namespace LockStepFrameWork.Tests
{
    public class ShortcutsTests
    {
        [Fact]
        public void ClearArray_ZeroesAllElements()
        {
            var array = new[] { 1, 2, 3, 4 };
            Shortcuts.ClearArray(array);

            Assert.Equal(new[] { 0, 0, 0, 0 }, array);
        }

        [Fact]
        public void Shift_MovesElementsByOffset()
        {
            var array = new[] { 1, 2, 3, 4, 5 };
            // Shift items in [0,2) right by 2 -> indices 2,3 receive values from 0,1.
            Shortcuts.Shift(array, 0, 2, 2);

            Assert.Equal(1, array[2]);
            Assert.Equal(2, array[3]);
        }

        [Fact]
        public void Shift_ZeroAmount_IsNoOp()
        {
            var array = new[] { 1, 2, 3 };
            Shortcuts.Shift(array, 0, 3, 0);

            Assert.Equal(new[] { 1, 2, 3 }, array);
        }

        [Fact]
        public void ULongBitMask_SetTrueSetFalseAndGet()
        {
            ulong mask = 0;
            Shortcuts.SetBitTrue(ref mask, 3);
            Shortcuts.SetBitTrue(ref mask, 40);

            Assert.True(Shortcuts.GetBit(mask, 3));
            Assert.True(Shortcuts.GetBit(mask, 40));
            Assert.False(Shortcuts.GetBit(mask, 4));

            Shortcuts.SetBitFalse(ref mask, 3);
            Assert.False(Shortcuts.GetBit(mask, 3));
            Assert.True(Shortcuts.GetBit(mask, 40));
        }

        [Fact]
        public void UIntBitMask_SetTrueSetFalseAndGet()
        {
            uint mask = 0;
            Shortcuts.SetBitTrue(ref mask, 0);
            Shortcuts.SetBitTrue(ref mask, 31);

            Assert.True(Shortcuts.GetBit(mask, 0));
            Assert.True(Shortcuts.GetBit(mask, 31));
            Assert.False(Shortcuts.GetBit(mask, 1));

            Shortcuts.SetBitFalse(ref mask, 0);
            Assert.False(Shortcuts.GetBit(mask, 0));
            Assert.True(Shortcuts.GetBit(mask, 31));
        }
    }
}
