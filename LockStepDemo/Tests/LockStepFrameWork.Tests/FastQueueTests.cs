using FastCollections;
using Xunit;

namespace LockStepFrameWork.Tests
{
    public class FastQueueTests
    {
        [Fact]
        public void AddAndPop_AreFifo()
        {
            var q = new FastQueue<int>();
            q.Add(1);
            q.Add(2);
            q.Add(3);

            Assert.Equal(3, q.Count);
            Assert.Equal(1, q.Pop());
            Assert.Equal(2, q.Pop());
            Assert.Equal(3, q.Pop());
            Assert.Equal(0, q.Count);
        }

        [Fact]
        public void Peek_AndPeekTail()
        {
            var q = new FastQueue<int>();
            q.Add(10);
            q.Add(20);
            q.Add(30);

            Assert.Equal(10, q.Peek());
            Assert.Equal(30, q.PeekTail());
            Assert.Equal(3, q.Count);
        }

        [Fact]
        public void Remove_DropsHead()
        {
            var q = new FastQueue<int>();
            q.Add(1);
            q.Add(2);
            q.Remove();

            Assert.Equal(1, q.Count);
            Assert.Equal(2, q.Peek());
        }

        [Fact]
        public void GrowsAndPreservesOrderWhenWrapping()
        {
            var q = new FastQueue<int>(4);

            // Force wrap-around: fill, drain part, then refill past capacity.
            for (int i = 0; i < 3; i++) q.Add(i);
            q.Pop();
            q.Pop();
            for (int i = 3; i < 20; i++) q.Add(i);

            // Remaining expected sequence: 2,3,...,19
            for (int expected = 2; expected < 20; expected++)
            {
                Assert.Equal(expected, q.Pop());
            }
            Assert.Equal(0, q.Count);
        }

        [Fact]
        public void ToArray_ReturnsItemsInOrder()
        {
            var q = new FastQueue<int>(2);
            q.Add(5);
            q.Add(6);
            q.Add(7); // triggers growth

            Assert.Equal(new[] { 5, 6, 7 }, q.ToArray());
        }

        [Fact]
        public void FastClear_ResetsCount()
        {
            var q = new FastQueue<int>();
            q.Add(1);
            q.Add(2);
            q.FastClear();

            Assert.Equal(0, q.Count);
        }

        [Fact]
        public void FullClear_ResetsCount()
        {
            var q = new FastQueue<int>();
            q.Add(1);
            q.FullClear();

            Assert.Equal(0, q.Count);
        }
    }
}
