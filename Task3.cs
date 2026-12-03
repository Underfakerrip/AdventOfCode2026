using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    internal class Day3
    {
        private static void SolveTask1()
        {
            string path = "";
            char[][] treeCoordinates = System.IO.File.ReadAllLines(path)
                .Select(x => x.ToCharArray())
                .ToArray();

            int counter = 0;

            for (int rowCount = 0; rowCount < treeCoordinates.Length; rowCount++)
            {
                char[] coordinateRow = treeCoordinates[rowCount];
                for (int i = 0; i < coordinateRow.Length; i++)
                {
                    if (coordinateRow[i] == '#')
                    {
                        for (int j = i+1; j < coordinateRow.Length; j++)
                        {
                            if (coordinateRow[j] == '#')
                            {
                                int distance = j - i;
                                if (rowCount + distance >= treeCoordinates.Length) continue;
                                if (treeCoordinates[rowCount + distance][i] == '#' && treeCoordinates[rowCount + distance][j] == '#') counter++;
                            }
                        }
                    }
                }
            }
            Console.WriteLine(counter);
        }
      
        private static void SolveTask2()
        {
            string path = "";
            char[][] treeCoordinates = System.IO.File.ReadAllLines(path)
                .Select(x => x.ToCharArray())
                .ToArray();

            int counter = 0;

            for (int rowCount = 0; rowCount < treeCoordinates.Length; rowCount++)
            {
                char[] coordinateRow = treeCoordinates[rowCount];
                for (int i = 0; i < coordinateRow.Length; i++)
                {
                    if (coordinateRow[i] == '#') // Found tree: Check for 'neighbour' trees reight from this tree and downwards
                    {
                        for (int j = rowCount; j < treeCoordinates.Length; j++) // Look downwards (starting with same row)
                        {
                            for (int k = i+1; k < coordinateRow.Length; k++) // Look right (starting with next column
                            {
                                if (treeCoordinates[j][k] == '#') // Found one
                                {
                                    // Get distance schema
                                    int distanceRight = k - i;
                                    int distanceDown =  j - rowCount;

                                    if (j + distanceRight >= treeCoordinates.Length || rowCount + distanceRight >= treeCoordinates.Length || k - distanceDown < 0 || i - distanceDown < 0) // Out of bounds check
                                    {
                                        continue;
                                    }
                                    if (treeCoordinates[j + distanceRight][k - distanceDown] == '#' && treeCoordinates[rowCount + distanceRight][i - distanceDown] == '#') // Check both missing coordinates
                                    {
                                        counter++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine(counter);
        }
    }
}
