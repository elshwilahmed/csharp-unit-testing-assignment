using System;
using FizzBuzz.Src;

namespace FizzBuzzTests.Tests
{
    public class FizzBuzzDetectorTests
    {
        [Fact]
        public void CreateInputList_ValidCreation_ReturnsListOfInputStrings()
        {
            var obj = new FizzBuzzDetector();

            var list = obj.CreateInputList("I want to prove,  myself ");

            Assert.Equal(new List<string>() { "I", "want", "to", "prove", "myself" }, list);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("  ")]
        [InlineData("")]

        public void GetOverlappings_NullOrWhiteSpaceInput_ThrowsArgumentException(string input)
        {
            var obj = new FizzBuzzDetector();

            Assert.Throws<ArgumentException>(() =>  obj.GetOverlappings(input));
        }

        [Fact]
        public void GetOverlappings_InputLengthLessThanValidConstraint_ThrowsArgumentOutOfRangeException()
        {
            var obj = new FizzBuzzDetector();

            Assert.Throws<ArgumentOutOfRangeException>(() => obj.GetOverlappings("input"));
        }
        [Fact]
        public void GetOverlappings_InputLengthMoreThanValidConstraint_ThrowsArgumentOutOfRangeException()
        {
            var obj = new FizzBuzzDetector();

            Assert.Throws<ArgumentOutOfRangeException>(() => obj.GetOverlappings(new string('a', 150)));
        }

       [Fact]
       public void GetOverlappings_ValidProcess_ReturnsRightOutput()
        {
            var obj = new FizzBuzzDetector();

            var res = obj.GetOverlappings("I want to prove,  myself ");

            Assert.Equal(2, res.Count);
            Assert.Equal("I want Fizz prove Buzz", res.Output);
        }

        [Fact]
        public void GetOverlappings_FifteenWords_ReplacesMultiplesAndCountsFizzBuzzOnce()
        {
            var obj = new FizzBuzzDetector();

            var res = obj.GetOverlappings("a b c d e f g h i j k l m n o");

            Assert.Equal(7, res.Count);
            Assert.Equal("a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz"
                            , res.Output);
        }
    }
}
