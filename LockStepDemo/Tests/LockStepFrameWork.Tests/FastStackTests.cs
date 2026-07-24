using FastCollections;
using Xunit;

namespace LockStepFrameWork.Tests
{
    public class FastStackTests
    {
        [Fact]
        public void AddAndPop_AreLifo()
        {
            var s = new FastStack<int>();
            s.Add(1);
            s.Add(2);
            s.Add(3);

            Assert.Equal(3, s.Count);
            Assert.Equal(3, s.Pop());
            Assert.Equal(2, s.Pop());
            Assert.Equal(1, s.Pop());
            Assert.Equal(0, s.Count);
        }

        [Fact]
        public void Peek_ReturnsTopWithoutRemoving()
        {
            var s = new FastStack<int>();
            s.Add(7);
            s.Add(9);

            Assert.Equal(9, s.Peek());
            Assert.Equal(2, s.Count);
        }

        [Fact]
        public void Indexer_GetAndSet()
        {
            var s = new FastStack<int>();
            s.Add(1);
            s.Add(2);
            s[0] = 100;

            Assert.Equal(100, s[0]);
            Assert.Equal(2, s[1]);
        }

        [Fact]
        public void GrowsCapacityWhenExceedingInitial()
        {
            var s = new FastStack<int>(2);
            for (int i = 0; i < 50; i++)
            {
                s.Add(i);
            }

            Assert.Equal(50, s.Count);
            Assert.True(s.Capacity >= 50);
            Assert.Equal(49, s.Peek());
        }

        [Fact]
        public void FastClear_ResetsCount()
        {
            var s = new FastStack<int>();
            s.Add(1);
            s.Add(2);
            s.FastClear();

            Assert.Equal(0, s.Count);
        }
    }
}
