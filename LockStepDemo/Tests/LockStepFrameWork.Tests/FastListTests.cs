using System.Collections.Generic;
using System.Linq;
using FastCollections;
using Xunit;

namespace LockStepFrameWork.Tests
{
    public class FastListTests
    {
        [Fact]
        public void Add_IncreasesCountAndIndexes()
        {
            var list = new FastList<int>();
            list.Add(10);
            list.Add(20);
            list.Add(30);

            Assert.Equal(3, list.Count);
            Assert.Equal(10, list[0]);
            Assert.Equal(20, list[1]);
            Assert.Equal(30, list[2]);
        }

        [Fact]
        public void Add_GrowsCapacityBeyondDefault()
        {
            var list = new FastList<int>();
            for (int i = 0; i < 100; i++)
            {
                list.Add(i);
            }

            Assert.Equal(100, list.Count);
            Assert.True(list.Capacity >= 100);
            Assert.Equal(99, list[99]);
        }

        [Fact]
        public void AddRange_FromArray()
        {
            var list = new FastList<int>();
            list.AddRange(new[] { 1, 2, 3 });
            list.AddRange(new[] { 4, 5 }, startIndex: 1, count: 1);

            Assert.Equal(new[] { 1, 2, 3, 5 }, list.ToArray());
        }

        [Fact]
        public void AddRange_FromOtherFastList()
        {
            var a = new FastList<int>();
            a.Add(1);
            a.Add(2);
            var b = new FastList<int>();
            b.Add(3);
            a.AddRange(b);

            Assert.Equal(new[] { 1, 2, 3 }, a.ToArray());
        }

        [Fact]
        public void Remove_RemovesFirstMatchAndReturnsBool()
        {
            var list = new FastList<int>();
            list.AddRange(new[] { 1, 2, 3, 2 });

            Assert.True(list.Remove(2));
            Assert.Equal(new[] { 1, 3, 2 }, list.ToArray());
            Assert.False(list.Remove(99));
        }

        [Fact]
        public void RemoveAt_ShiftsElements()
        {
            var list = new FastList<int>();
            list.AddRange(new[] { 10, 20, 30, 40 });
            list.RemoveAt(1);

            Assert.Equal(new[] { 10, 30, 40 }, list.ToArray());
        }

        [Fact]
        public void Contains_ReflectsMembership()
        {
            var list = new FastList<int>();
            list.AddRange(new[] { 5, 6, 7 });

            Assert.True(list.Contains(6));
            Assert.False(list.Contains(42));
        }

        [Fact]
        public void Reverse_ReversesElements()
        {
            var list = new FastList<int>();
            list.AddRange(new[] { 1, 2, 3, 4 });
            list.Reverse();

            Assert.Equal(new[] { 4, 3, 2, 1 }, list.ToArray());
        }

        [Fact]
        public void Clear_ResetsCount()
        {
            var list = new FastList<int>();
            list.AddRange(new[] { 1, 2, 3 });
            list.Clear();

            Assert.Equal(0, list.Count);
            Assert.Empty(list.ToArray());
        }

        [Fact]
        public void CopyConstructor_ClonesData()
        {
            var original = new FastList<int>();
            original.AddRange(new[] { 1, 2, 3 });
            var copy = new FastList<int>(original);
            copy[0] = 99;

            Assert.Equal(1, original[0]);
            Assert.Equal(99, copy[0]);
        }

        [Fact]
        public void TrimmedArray_ReturnsExactlyCountItems()
        {
            var list = new FastList<int>(16);
            list.Add(1);
            list.Add(2);

            Assert.Equal(new[] { 1, 2 }, list.TrimmedArray);
        }

        [Fact]
        public void Enumerator_YieldsAllItems()
        {
            var list = new FastList<int>();
            list.AddRange(new[] { 1, 2, 3 });

            var collected = new List<int>();
            foreach (var item in list)
            {
                collected.Add(item);
            }

            Assert.Equal(new[] { 1, 2, 3 }, collected.ToArray());
            Assert.Equal(6, list.Sum());
        }
    }
}
