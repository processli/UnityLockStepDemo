using FastCollections;
using Xunit;

namespace LockStepFrameWork.Tests
{
    public class BiDictionaryTests
    {
        [Fact]
        public void Add_AllowsForwardLookup()
        {
            var dict = new BiDictionary<int, string>();
            dict.Add(1, "one");
            dict.Add(2, "two");

            Assert.Equal("one", dict[1]);
            Assert.Equal("two", dict[2]);
        }

        [Fact]
        public void GetReversed_LooksUpKeyFromValue()
        {
            var dict = new BiDictionary<int, string>();
            dict.Add(1, "one");
            dict.Add(2, "two");

            Assert.Equal(1, dict.GetReversed("one"));
            Assert.Equal(2, dict.GetReversed("two"));
        }

        [Fact]
        public void TryGetValueReversed_ReflectsMembership()
        {
            var dict = new BiDictionary<int, string>();
            dict.Add(5, "five");

            Assert.True(dict.TryGetValueReversed("five", out int key));
            Assert.Equal(5, key);
            Assert.False(dict.TryGetValueReversed("missing", out _));
        }

        [Fact]
        public void Remove_ClearsBothDirections()
        {
            var dict = new BiDictionary<int, string>();
            dict.Add(1, "one");
            dict.Remove(1, "one");

            Assert.False(dict.ContainsKey(1));
            Assert.False(dict.TryGetValueReversed("one", out _));
        }
    }
}
