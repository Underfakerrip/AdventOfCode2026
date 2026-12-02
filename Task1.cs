using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    internal class Day1
    {
        private static void SolveTask()
        {
            string path = "";
            int result = System.IO.File.ReadAllLines(path)
                .Select(x => Convert.ToInt32(x))
                .GroupBy(x => x)
                .OrderByDescending(x => x.Count()) // OderBy() for second task
                .Take(3)
                .Aggregate(1, (a, b) => a * b.Key);

            Console.WriteLine(result);
        }
    }
}
