using System;
using System.Text;
using FizzBuzz;

namespace FizzBuzz.Src
{
    public class FizzBuzzDetector
    {   
        public List<string> CreateInputList(string input)
        {
            List<string> inputWords = new();

            int startidx = 0, length = 0;
            bool notAlpha = false;
            for (int i = 0; i < input.Length; i++)
            {
                if (char.IsLetterOrDigit(input[i]) && i == 0)
                    startidx = i;
                else if (char.IsLetterOrDigit(input[i]) && !char.IsLetterOrDigit(input[i - 1]))
                {
                    notAlpha = false;
                    startidx = i;
                }

                if (!char.IsLetterOrDigit(input[i]) && notAlpha == false)
                {
                    notAlpha = true;
                    length = i - startidx;
                    inputWords.Add(input.Substring(startidx, length));
                }
            }

            if (notAlpha == false)
                inputWords.Add(input.Substring(startidx));

            return inputWords;
        }

        public FizzBuzzResult GetOverlappings(string input)
        {
            if(string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("input");

            if(input.Length < 7 || input.Length > 100)
                throw new ArgumentOutOfRangeException("input");

            List<string> inputWords = CreateInputList(input);
            int count = 0;
            string output = "";


            for (int i = 0; i < inputWords.Count; i++)
            {
                var idx = i + 1;
                if (idx % 3 == 0 && idx % 5 == 0)
                {
                    count++;
                    inputWords[i] = "FizzBuzz";
                }
                else if (idx % 3 == 0)
                {
                    count++;
                    inputWords[i] = "Fizz";
                }
                else if (idx % 5 == 0)
                {
                    count++;
                    inputWords[i] = "Buzz";
                }
            }

            output = string.Join(" ", inputWords);
            return new FizzBuzzResult(output, count) { };
        }
        
        
    }

}
