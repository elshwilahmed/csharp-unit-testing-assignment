using System;

namespace FizzBuzz.Src
{
    public class FizzBuzzResult
    {
        public FizzBuzzResult(string output, int count)
        {
            Output = output;
            Count = count;
        }
        public string Output { private set; get; }
        public int Count { private set; get; }
    }
}
