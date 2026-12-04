using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    internal class Day4
    {
        private static void SolveTask()
        {
            string path = "";
            char[][] charLines = System.IO.File.ReadAllLines(path)
                .Select(x => x.ToCharArray())
                .ToArray();
            int counter = 0;
            foreach (var line in charLines)
            {
                int numberOfDifferentLetters = line
                    .Where(x => x != '?')
                    .GroupBy(x => x)
                    .Count();
                if (numberOfDifferentLetters < 2) counter++;
                else
                {
                    for(int i = numberOfDifferentLetters; i <= line.Length; i++)
                    {
                        bool overlap = line
                            .Select((item, index) => new
                            {
                                Letter = item,
                                Number = index % i // Modulos
                            })
                            .Where(x => x.Letter != '?')
                            .GroupBy(x => x.Number).ToList()
                            .Any(x => x.Distinct().Count() > 1);
                        if (overlap) counter++;
                        else break;
                    }
                    counter += numberOfDifferentLetters;
                }
            }
            System.Console.WriteLine(counter);
        }
    }
}
