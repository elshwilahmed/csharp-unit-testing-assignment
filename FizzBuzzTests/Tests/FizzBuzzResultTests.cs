using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FizzBuzz.Src;

namespace FizzBuzzTests.Tests
{
    public class FizzBuzzResultTests
    {
        [Fact]
        public void Constructor_ValidProcess_ReturnsRightData()
        {
            var obj = new FizzBuzzResult("output 1", 5);

            Assert.NotNull(obj);
            Assert.Equal("output 1", obj.Output);
            Assert.Equal(5, obj.Count);
        }
    }
}
