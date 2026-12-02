using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    internal class Day2
    {
        private static void SolveTask1()
        {
            string path = "";
            List<int> lettersAsNumbers = System.IO.File.ReadAllText(path)
                .Select(x =>
                {
                    switch (x)
                    {
                        case 'r': return 1;
                        case 'o': return 2;
                        case 'y': return 3;
                        case 'g': return 4;
                        case 'b': return 5;
                        case 'v': return 6;
                        default: return 0;
                    }
                })
                .ToList();

            int currentLetterValue = 1; // Representing 'r'
            int res = 0;
            foreach (int number in lettersAsNumbers)
            {
                if (currentLetterValue == number) 
                {
                    res += 6;
                }
                else
                {
                    res += (number + 6 - currentLetterValue) % 6;
                }
                currentLetterValue = number;
            }
            
            System.Console.WriteLine(res);
        }
      
        private static void SolveTask2()
        {
            string path = "";
            List<char> chars = ("r" + System.IO.File.ReadAllText(path)) // Add an additional 'r' as we subtract one later
                .ToCharArray()
                .ToList(); 

            Dictionary<char, int> letterValues = new Dictionary<char, int>()
            {
                {'r', 1}, {'o', 2}, {'y', 3}, {'g', 4}, {'b', 5}, {'v', 6}
            };     

            // Get Letters in highest value order (but keep 'r' always as first letter as it is the start)
            List<char> letters = new List<char>(){'r'} // Add 'r' to always keep it at first position
                .Concat(letterValues
                    .Skip(1) // Skip 'r'; only order the remaining letters
                    .OrderByDescending(x => x.Value)
                    .Select(x => x.Key)
                )
                .ToList();            

            int res = 0;
            char lastLetter = 'r';
            while (letters.Count != 0)
            {
                if (chars.Contains(letters[0]))
                {
                    // Single letter distance (between different letters)
                    res += (letterValues[letters[0]] + 6 - letterValues[lastLetter]) % 6;
                    lastLetter = letters[0];
                }
                res += Math.Max(chars.Count(x => x == letters[0]) - 1, 0) * 6; // Calculate distance between same letters (subtract one as the first is already processed)
                chars.RemoveAll(x => x == letters[0]); // Efficiency
                letters.Remove(letters[0]);
                if (letters.Count == 0) break;
            }

            Console.WriteLine(res);
        }
    }
}
