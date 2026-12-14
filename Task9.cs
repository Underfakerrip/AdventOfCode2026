using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    public class Coordinate
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char Symbol { get; set; }

        public Coordinate(int x, int y)
        {
            X = x;
            Y = y;
        }

        // Helpful to identify coordinates
        public bool Equals(object? coord)
        {
            if (coord == null) return false;
            if (this == coord) return true;
            if (coord is not Coordinate)
            {
                return false;
            }
            return ((Coordinate)coord).X == X && ((Coordinate)coord).Y == Y;
        }
    }

    
      
    internal class Day9
    {
        // Second task follows the first one as the result of first is base for it.
        // The idea is to store all possible symbols for each coordinate and whenever a neighbour changes, the possible symbols are reduced.
        // For example: If the right neighbour is set to 'F' the elment cannot be an '-', 'F' or 'L' as this would conflict with the F.
        // Whenever the remaining symbols for a coordinate contains only one element, the coordinate can be set.
        // To identify all symbol, it is used that ther emust be only one cycle with all coordinates and therefore we identify paths and reduce their neighbour symbol possiblity by those symbol that would create a cycle.
        private static void SolveTask()
        {
            string path = "";
            string lines = File.ReadAllLines(path);

            char[][] mainboard = lines
                .Select(x => x.ToCharArray())
                .ToArray();
            mainboard[0][0] = 'F';
            mainboard[0][mainboard[0].Length-1] = '7';
            mainboard[mainboard.Length-1][0] = 'L';
            mainboard[mainboard.Length-1][mainboard[0].Length-1] = 'J';

            // Foreach element: Determine the obvious symbols.
            // If one element was set, do a whole new loop, as new coordinates could be determined  
            bool goOn = false;
            do
            {
                goOn = false;
                for (int x = 0; x < mainboard.Length; x++)
                {
                    for (int y = 0; y < mainboard[0].Length; y++)
                    {
                        if (mainboard[x][y] == '.')
                        {
                            char c = GetValue(mainboard, x, y);
                            if (c != '.')
                            {
                                goOn = true;
                                mainboard[x][y] = c;
                            }
                        }
                    }
                }
            }
            while (goOn);

            // Calculate the result
            long result = 0;

            Dictionary<char, int> printTimes = new Dictionary<char, int>()
            {
                { '|', 2 },
                { '-', 3 },
                { 'F', 5 },
                { '7', 7 },
                { 'L', 11 },
                { 'J', 13 },
            };

            for (int x = 0; x < mainboard.Length; x++)
            {
                for (int y = 0; y < mainboard[0].Length; y++)
                {
                    char c = mainboard[x][y];
                    if (c != '.' && c != '#')
                    {
                        int factor = 1 + x + (1000 * y);
                        result += factor * printTimes[c];
                    }
                }
            }

            Console.WriteLine("Result task 1: " + result);


            
            /*********************************/
            /******** Start of part 2 ********/
            /*********************************/

            // Determine all possible symbols for each coordinate depending on its neighbour symbols
            List<char>[][] positionPossibilities = mainboard
                .Select(x => x
                    .Select(y => new List<char>())
                    .ToArray())
                .ToArray();

            for (int i = 0; i < positionPossibilities.Length; i++)
            {
                for (int j = 0; j < positionPossibilities[0].Length; j++)
                {
                    positionPossibilities[i][j] = GetPossibilities(i, j, mainboard);
                }
            }

            // CheckForEasyCycles(mainboard, positionPossibilities); // Check the comment in the method

            // Create paths (each path is represented by a list of Coordinate where the path flow is defined by the order in the list)
            // New elements are put into a new path. 
            // For each element: Check if there is linking neighbour (one the lement must be connected to) which is already in a path: Add the element to this path
            List<List<Coordinate>> paths = new List<List<Coordinate>>() { new List<Coordinate>() { new Coordinate(0, 0) { Symbol = 'F' } } };

            for(int i = 0; i < mainboard.Length; i++)
            {
                for(int j = 0; j < mainboard[0].Length; j++)
                {

                    if ((i == 0 && j == 0) || mainboard[i][j] == '#' || mainboard[i][j] == '.') continue; // We can always start at top left corner second element as the first one is already known and set

                    Coordinate coordToAdd = new Coordinate(i, j) { Symbol = mainboard[i][j] };
                    // We only have to check, if there is a connection to the left or top
                    if (i != 0) // Check above coordinate
                    {
                        Coordinate aboveCoord = new Coordinate(i - 1, j) { Symbol = mainboard[i - 1][j] };
                        if (_aboveChars.Contains(aboveCoord.Symbol)) // Add to cycle
                        {
                            AddCoordinateAndMerge(coordToAdd, paths);
                            continue;
                        }

                    }
                    if (j != 0)
                    {
                        Coordinate leftCoord = new Coordinate(i, j - 1) { Symbol = mainboard[i][j-1] };
                        if (_leftChars.Contains(leftCoord.Symbol)) // Add to cycle
                        {
                            AddCoordinateAndMerge(coordToAdd, paths);
                            continue;
                        }
                    }
                    paths.Add(new List<Coordinate>() { coordToAdd });
                }
            }

            CheckPathNeighbours(mainboard, positionPossibilities, paths);

            result = 0;

            for (int x = 0; x < mainboard.Length; x++)
            {
                for (int y = 0; y < mainboard[0].Length; y++)
                {
                    char c = mainboard[x][y];
                    if (c != '.' && c != '#')
                    {
                        int factor = 1 + x + (1000 * y);
                        result += factor * printTimes[c];
                    }
                }
            }

            Console.WriteLine("Result task 2: " + result);
        }

        /// <summary>
        /// Gets the obvious value if possible for a specific coordinate
        /// </summary>
        private static char GetValue(char[][] mainboard, int x, int y)
        {
            List<char> possibilities = GetPossibilities(x, y, mainboard);
            return possibilities.Count() == 1 ? possibilities.First() : '.';
        }

        private static char[] _aboveChars = ['|', '7', 'F'];
        private static char[] _beneathChars = ['|', 'L', 'J'];
        private static char[] _leftChars = ['-', 'L', 'F'];
        private static char[] _rightChars = ['-', '7', 'J'];
      
        /// <summary>
        /// Calculates all possible symbols for a coordinate depending on its neighbour symbols
        /// </summary>
        static List<char> GetPossibilities(int x, int y, char[][] mainboard)
        {
            if (mainboard[x][y] != '.') return new List<char>() { mainboard[x][y] };
            List<char> possibilities = ['7', '|', '-', 'J', 'L', 'F'];
            
            char aboveChar = x == 0 ? '-' : mainboard[x - 1][y];
            char beneathChar = (x == mainboard.Length - 1) ? '-' : mainboard[x + 1][y];
            char rightChar = (y == mainboard[0].Length - 1) ? '|' : mainboard[x][y + 1];
            char leftChar = y == 0 ? '|' : mainboard[x][y - 1];

            aboveChar = aboveChar == '#' ? '-' : aboveChar;
            beneathChar = beneathChar == '#' ? '-' : beneathChar;
            rightChar = rightChar == '#' ? '|' : rightChar;
            leftChar = leftChar == '#' ? '|' : leftChar;


            if (aboveChar != '.' && !_aboveChars.Contains(aboveChar))
            {
                possibilities.RemoveAll(x => _beneathChars.Contains(x));
            }
            else if (_aboveChars.Contains(aboveChar))
            {
                possibilities.RemoveAll(x => !_beneathChars.Contains(x));
            }
            if (beneathChar != '.' && !_beneathChars.Contains(beneathChar))
            {
                possibilities.RemoveAll(x => _aboveChars.Contains(x));
            }
            else if (_beneathChars.Contains(beneathChar))
            {
                possibilities.RemoveAll(x => !_aboveChars.Contains(x));
            }
            if (leftChar != '.' && !_leftChars.Contains(leftChar))
            {
                possibilities.RemoveAll(x => _rightChars.Contains(x));
            }
            else if (_leftChars.Contains(leftChar))
            {
                possibilities.RemoveAll(x => !_rightChars.Contains(x));
            }
            if (rightChar != '.' && !_rightChars.Contains(rightChar))
            {
                possibilities.RemoveAll(x => _leftChars.Contains(x));
            }
            else if (_rightChars.Contains(rightChar))
            {
                possibilities.RemoveAll(x => !_leftChars.Contains(x));
            }
            return possibilities;
        }

        /// <summary>
        /// Adds the identified symbol to the coordinate and calls the merge into path function.<br/>
        /// Merge is only done after paths are created (not for task 1)
        /// </summary>
        static void SetValueToCoordinate(int x, int y, char c, char[][] mainboard, List<char>[][] positionPossibilities, List<List<Coordinate>> paths = null)
        {
            if (mainboard[x][y] != '.')
            {
                return;
            }
            mainboard[x][y] = c;

            // If paths are already created: Add element into related path(s)
            if (paths != null) AddCoordinateAndMerge(new Coordinate(x, y) { Symbol = c }, paths);
            
            // Check all neighbour elements if they are not already defined.
            // Reduce there possible symbols and set it if only one remains.
            if (x != 0 && mainboard[x - 1][y] == '.') // Element above
            {
                List<char> abovePossibilities = GetPossibilities(x - 1, y, mainboard);
                positionPossibilities[x-1][y].RemoveAll(p => !abovePossibilities.Contains(p));
                if (positionPossibilities[x - 1][y].Count == 1)
                {
                    SetValueToCoordinate(x - 1, y, positionPossibilities[x - 1][y].First(), mainboard, positionPossibilities, paths);
                }
            }
            if (x != mainboard.Length - 1 && mainboard[x + 1][y] == '.') // Element beneath
            {
                List<char> beneathPossibilities = GetPossibilities(x + 1, y, mainboard);
                positionPossibilities[x + 1][y].RemoveAll(p => !beneathPossibilities.Contains(p));
                if (positionPossibilities[x + 1][y].Count == 1)
                {
                    SetValueToCoordinate(x + 1, y, positionPossibilities[x + 1][y].First(), mainboard, positionPossibilities, paths);
                }
            }
            if (y != 0 && mainboard[x][y - 1] == '.') // Element left
            {
                List<char> leftPossibilities = GetPossibilities(x, y - 1, mainboard);
                positionPossibilities[x][y - 1].RemoveAll(p => !leftPossibilities.Contains(p));
                if (positionPossibilities[x][y - 1].Count == 1)
                {
                    SetValueToCoordinate(x, y - 1, positionPossibilities[x][y - 1].First(), mainboard, positionPossibilities, paths);
                }
            }
            if (y != mainboard[0].Length - 1 && mainboard[x][y + 1] == '.') // Element right
            {
                List<char> rightPossibilities = GetPossibilities(x, y + 1, mainboard);
                positionPossibilities[x][y + 1].RemoveAll(p => !rightPossibilities.Contains(p));
                if (positionPossibilities[x][y + 1].Count == 1)
                {
                    SetValueToCoordinate(x, y + 1, positionPossibilities[x][y + 1].First(), mainboard, positionPossibilities, paths);
                }
            }
        }

        /// <summary>
        /// Adds a coordinate into an existing path or a new one.<br/>
        /// If the elments links two paths: merge them into one and remove the other.
        /// </summary>
        static void AddCoordinateAndMerge(Coordinate coordToAdd, List<List<Coordinate>> paths)
        {
            // Depending on the symbol, detect what the two neighbour coordinates are
            int xFirst = 0, yFirst = 0, xSecond = 0, ySecond = 0;

            switch(coordToAdd.Symbol)
            {
                case '|':
                    xFirst = coordToAdd.X - 1;
                    yFirst = coordToAdd.Y;
                    xSecond = coordToAdd.X + 1;
                    ySecond = coordToAdd.Y;
                    break;
                case '-':
                    xFirst = coordToAdd.X;
                    yFirst = coordToAdd.Y - 1;
                    xSecond = coordToAdd.X;
                    ySecond = coordToAdd.Y + 1;
                    break;
                case '7':
                    xFirst = coordToAdd.X;
                    yFirst = coordToAdd.Y - 1;
                    xSecond = coordToAdd.X + 1;
                    ySecond = coordToAdd.Y;
                    break;
                case 'F':
                    xFirst = coordToAdd.X;
                    yFirst = coordToAdd.Y + 1;
                    xSecond = coordToAdd.X + 1;
                    ySecond = coordToAdd.Y;
                    break;
                case 'L':
                    xFirst = coordToAdd.X - 1;
                    yFirst = coordToAdd.Y;
                    xSecond = coordToAdd.X;
                    ySecond = coordToAdd.Y + 1;
                    break;
                case 'J':
                    xFirst = coordToAdd.X - 1;
                    yFirst = coordToAdd.Y;
                    xSecond = coordToAdd.X;
                    ySecond = coordToAdd.Y - 1;
                    break;
            }

            // Check if one or two of the neighbour coordinates exist in the paths
            Coordinate coordFirst = paths.SelectMany(x => x).FirstOrDefault(x => x.X == xFirst && x.Y == yFirst);
            Coordinate coordSecond = paths.SelectMany(x => x).FirstOrDefault(x => x.X == xSecond && x.Y == ySecond);

            if(coordFirst != null && coordSecond != null) // Two paths: Merge
            {
                List<Coordinate> firstPath = paths.First(x => x.Any(y => y.Equals(coordFirst)));
                List<Coordinate> secondPath = paths.First(x => x.Any(y => y.Equals(coordSecond)));
                if (firstPath == secondPath) // Just for debugging
                {
                    if (paths.Count > 2)
                    {
                        throw new Exception(); 
                    }
                    else
                    {
                        Console.WriteLine("Finish!!!!!");
                    }
                }
                else // Mergen
                {
                    Coordinate coordPath1First = firstPath.First();
                    Coordinate coordPath1Last = firstPath.Last();
                    if (coordFirst.Equals(coordPath1First)) // The first neighbour is at the beginning of the path: Add the element at the beginning
                    {
                        firstPath.Insert(0, coordToAdd);
                        Coordinate coordPath2First = secondPath.First();
                        if (coordPath2First.Equals(coordSecond)) // The second neighbour is also the first element in the second path: Reverse the second path
                        {
                            secondPath.Reverse();
                        }
                        // Insert second path at the beginning of the first path
                        firstPath.InsertRange(0, secondPath);
                    }
                    else if (coordFirst.Equals(coordPath1Last)) // The first neighbour is at the end of first path: Append the lement at the end
                    {
                        firstPath.Add(coordToAdd);
                        Coordinate coordPath2Last = secondPath.Last();
                        if (coordPath2Last.Equals(coordSecond)) // The second neighbour is at the end of the second path: Reverse it.
                        {
                            secondPath.Reverse();
                        }
                        // Append second part at the end of first
                        firstPath.AddRange(secondPath);
                    }
                    paths.Remove(secondPath);
                }
            }
            else if (coordFirst == null && coordSecond == null) // NO paths found: Create new path for the element
            {
                paths.Add(new List<Coordinate>() { coordToAdd });
            }
            else // Only one neighbour and therefore path found: Add elment into it
            {
                if (coordFirst == null) coordFirst = coordSecond;
                List<Coordinate> path = paths.First(x => x.Any(y => y.Equals(coordFirst)));
                Coordinate coordPathFirst = path.First();
                if (coordFirst.Equals(coordPathFirst)) // If nieghbour element is at the beginning of the path: Add element at the beginning
                {
                    path.Insert(0, coordToAdd);
                }
                else // Neighbour is at the end pf the path: Append element at the end
                {
                    path.Add(coordToAdd);
                }
            }
        }

        /// <summary>
        /// Check if both ends of a path could have a cycle if two neighbour elements are added with the matching symbol.<br/>
        /// Remove these symbol from the possibilities list for these neighbour elements.<br/>
        /// Whenever such an element has only one possible symbol left: Set this element and merge it into the respective path.
        /// </summary>
        public static void CheckPathNeighbours(char[][] mainboard, List<char>[][] possibilities, List<List<Coordinate>> paths)
        {
            bool goOn = true;
            while(paths.Count > 1 && goOn)
            {
                goOn = false;
                List<List<Coordinate>> pathsWithNeighbourCoordinates = paths
                    .Where(x => x.Count >= 2) // Single element paths cannot have two neighbours
                    .ToList();

                if (pathsWithNeighbourCoordinates.Count > 0)
                {
                    foreach (var path in pathsWithNeighbourCoordinates)
                    {
                        Coordinate firstCoordinate = path.First(); // Beginning of the path
                        Coordinate secondCoordinate = path.Last(); // End of the path

                        Coordinate coordinateHelper = path[1]; // Helper to identify what the 'direction' comes next (for example: The path starts with an 'F', the neighbour could be right or beneath. The helper answers, which direction to choose as the helper occupies the other one)
                        

                        Coordinate neighbourCoordinate1 = GetNeighbour(firstCoordinate, coordinateHelper);
                        coordinateHelper = path[^2];
                        Coordinate neighbourCoordinate2 = GetNeighbour(secondCoordinate, coordinateHelper);

                        if (mainboard[neighbourCoordinate1.X][neighbourCoordinate1.Y] != '.' && mainboard[neighbourCoordinate2.X][neighbourCoordinate2.Y] != '.')
                        {
                            continue;
                        }

                        // Check if both neighbours (one from start and one from end) are also neighbours
                        if ((neighbourCoordinate1.X == neighbourCoordinate2.X && Math.Abs(neighbourCoordinate1.Y - neighbourCoordinate2.Y) == 1) ||
                            (neighbourCoordinate1.Y == neighbourCoordinate2.Y && Math.Abs(neighbourCoordinate1.X - neighbourCoordinate2.X) == 1))
                        {
                            // As they are neighbours it is not possible to set the symbol to close the cycle. Get the related forbidden symbol
                            char firstForbiddenSymbol = GetClosingPathSymbol(neighbourCoordinate1, firstCoordinate, neighbourCoordinate2);
                            char secondForbiddenSymbol = GetClosingPathSymbol(neighbourCoordinate2, secondCoordinate, neighbourCoordinate1);

                            // Remove the forbidden symbol for both coordinates
                            List<char> firstPossibilities = possibilities[neighbourCoordinate1.X][neighbourCoordinate1.Y];
                            List<char> secondPossibilities = possibilities[neighbourCoordinate2.X][neighbourCoordinate2.Y];

                            firstPossibilities.Remove(firstForbiddenSymbol);
                            secondPossibilities.Remove(secondForbiddenSymbol);

                            // Check if only one possible symbol is left and process the coordinate (set and merge into path)
                            if (firstPossibilities.Count == 1)
                            {
                                SetValueToCoordinate(neighbourCoordinate1.X, neighbourCoordinate1.Y, firstPossibilities.First(), mainboard, possibilities, paths);
                                goOn = true;
                            }
                            if (secondPossibilities.Count == 1)
                            {
                                SetValueToCoordinate(neighbourCoordinate2.X, neighbourCoordinate2.Y, secondPossibilities.First(), mainboard, possibilities, paths);
                                goOn = true;
                            }
                        }                        
                    }
                }
            }
        }

        /// <summary>
    		/// Gets the neighbour that is the successor or predecessor for a path
    		/// </summary>
        static Coordinate GetNeighbour(Coordinate firstCoordinate, Coordinate coordinateHelper)
        {
            Coordinate neighbourCoordinate = null;
            // Get both neighbours
            if (firstCoordinate.X < coordinateHelper.X) // Above (7, |, F)
            {
                switch (firstCoordinate.Symbol)
                {
                    case '7':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X, firstCoordinate.Y - 1);
                        break;
                    case '|':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X - 1, firstCoordinate.Y);
                        break;
                    case 'F':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X, firstCoordinate.Y + 1);
                        break;
                }
            }
            else if (firstCoordinate.X > coordinateHelper.X) // Beneath (L, |, J)
            {
                switch (firstCoordinate.Symbol)
                {
                    case 'J':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X, firstCoordinate.Y - 1);
                        break;
                    case '|':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X + 1, firstCoordinate.Y);
                        break;
                    case 'L':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X, firstCoordinate.Y + 1);
                        break;
                }
            }
            else if (firstCoordinate.Y > coordinateHelper.Y) // Right (7, -, J)
            {
                switch (firstCoordinate.Symbol)
                {
                    case 'J':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X - 1, firstCoordinate.Y);
                        break;
                    case '-':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X, firstCoordinate.Y + 1);
                        break;
                    case '7':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X + 1, firstCoordinate.Y);
                        break;
                }
            }
            else  // Left (L, -, F)
            {
                switch (firstCoordinate.Symbol)
                {
                    case 'L':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X - 1, firstCoordinate.Y);
                        break;
                    case '-':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X, firstCoordinate.Y - 1);
                        break;
                    case 'F':
                        neighbourCoordinate = new Coordinate(firstCoordinate.X + 1, firstCoordinate.Y);
                        break;

                }
            }
            return neighbourCoordinate;
        }

        /// <summary>
        /// Gets the symbol to close a cycle and which is therefore forbidden
        /// </summary>
        static char GetClosingPathSymbol(Coordinate coordinateToCheck, Coordinate pathCoordinate, Coordinate secondNeighbourCoordinate)
        {
            // If path coordinate is left/right/above/beneath
            List<char> possibleSymbols = _aboveChars.ToList();
            if (pathCoordinate.X == coordinateToCheck.X - 1) // Above
            {
                possibleSymbols = _beneathChars.ToList();
            }
            else if (pathCoordinate.Y == coordinateToCheck.Y + 1) // Right
            {
                possibleSymbols = _leftChars.ToList();
            }
            else if (pathCoordinate.Y == coordinateToCheck.Y - 1) // Left
            {
                possibleSymbols = _rightChars.ToList();
            }

            // Position of the coordinates new neighbour
            if (secondNeighbourCoordinate.X == coordinateToCheck.X + 1) // beneath
            {
                return possibleSymbols.First(x => _aboveChars.Contains(x));
            }
            else if (secondNeighbourCoordinate.X == coordinateToCheck.X - 1) // Above
            {
                return possibleSymbols.First(x => _beneathChars.Contains(x));
            }
            else if (secondNeighbourCoordinate.Y == coordinateToCheck.Y + 1) // Right
            {
                return possibleSymbols.First(x => _leftChars.Contains(x));
            }
            else // Left
            {
                return possibleSymbols.First(x => _rightChars.Contains(x));
            }
        }


        /******   Unnecessary for solution    ********/

      


        // The following is to handle easy cycle constellations like F7 where beneath no LJ can be placed as this would result in a cycle (or F7 cannot be placed above LJ). 
        // That's the same for:
        // F7
        // LJ
        //
        // There is also the option to have | or - next to those symbols:
        // F--  (no 7 allowed) 
        // L--  (no J allowed)
        //
        // and again vertical example:
        // F7
        // ||
        // ||
        //
        // (no L and J allowed)
        //
        // These cases redcuces the remaining possibilities resulting in identifying nearly 1000 positions exactly.
        // There are handled by the final part of the algorithm and therefore it is not necessary (maybe check performance?)
        private static void CheckForEasyCycles(char[][] mainboard, List<char>[][] positionPossibilities)
        {
            bool goOn = true;
            while (goOn)
            {
                goOn = false;
                for (int i = 0; i < positionPossibilities.Length; i++)
                {
                    for (int j = 0; j < positionPossibilities[0].Length; j++)
                    {
                        if (mainboard[i][j] == 'F' && mainboard[i][j + 1] == '7')
                        {
                            if (GetVerticalPartner(positionPossibilities, mainboard, i, j, out int partnerX))
                            {
                                List<char> pos1 = positionPossibilities[partnerX][j];
                                List<char> pos2 = positionPossibilities[partnerX][j + 1];
                                pos1.Remove('L');
                                pos2.Remove('J');
                                if (pos1.Count == 1)
                                {
                                    SetValueToCoordinate(partnerX, j, pos1.First(), mainboard, positionPossibilities);
                                }
                                if (pos2.Count == 1)
                                {
                                    SetValueToCoordinate(partnerX, j + 1, pos2.First(), mainboard, positionPossibilities);
                                }
                                goOn = true;
                            }
                        }

                        if (mainboard[i][j] == 'L' && mainboard[i][j + 1] == 'J')
                        {
                            if (GetVerticalPartner(positionPossibilities, mainboard, i, j, out int partnerX))
                            {
                                List<char> pos1 = positionPossibilities[partnerX][j];
                                List<char> pos2 = positionPossibilities[partnerX][j + 1];
                                pos1.Remove('F');
                                pos2.Remove('7');
                                if (pos1.Count == 1)
                                {
                                    SetValueToCoordinate(partnerX, j, pos1.First(), mainboard, positionPossibilities);
                                }
                                if (pos2.Count == 1)
                                {
                                    SetValueToCoordinate(partnerX, j + 1, pos2.First(), mainboard, positionPossibilities);
                                }
                                goOn = true;
                            }
                        }
                    }
                }

                for (int j = 0; j < mainboard[0].Length; j++)
                {
                    for (int i = 0; i < mainboard.Length; i++)
                    {
                        if (mainboard[i][j] == 'F' && mainboard[i + 1][j] == 'L')
                        {
                            if (GetHorizontalPartner(positionPossibilities, mainboard, i, j, out int partnerY))
                            {
                                List<char> pos1 = positionPossibilities[i][partnerY];
                                List<char> pos2 = positionPossibilities[i + 1][partnerY];
                                pos1.Remove('7');
                                pos2.Remove('J');
                                if (pos1.Count == 1)
                                {
                                    SetValueToCoordinate(i, partnerY, pos1.First(), mainboard, positionPossibilities);
                                }
                                if (pos2.Count == 1)
                                {
                                    SetValueToCoordinate(i + 1, partnerY, pos2.First(), mainboard, positionPossibilities);
                                }
                                goOn = true;
                            }
                        }

                        if (mainboard[i][j] == '7' && mainboard[i + 1][j] == 'J')
                        {
                            if (GetHorizontalPartner(positionPossibilities, mainboard, i, j, out int partnerY))
                            {
                                List<char> pos1 = positionPossibilities[i][partnerY];
                                List<char> pos2 = positionPossibilities[i + 1][partnerY];
                                pos1.Remove('F');
                                pos2.Remove('L');
                                if (pos1.Count == 1)
                                {
                                    SetValueToCoordinate(i, partnerY, pos1.First(), mainboard, positionPossibilities);
                                }
                                if (pos2.Count == 1)
                                {
                                    SetValueToCoordinate(i + 1, partnerY, pos2.First(), mainboard, positionPossibilities);
                                }
                                goOn = true;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Identifies the matching element for an easy cycle if available
        /// </summary>
        static bool GetHorizontalPartner(List<char>[][] positionPossibilities, char[][] mainBoard, int x, int y, out int partnerY)
        {
            partnerY = -1;
            if (mainBoard[x][y] == 'F') // From left to right
            {
                for(int j = y + 1; j < mainBoard[0].Length; j++)
                {
                    if (positionPossibilities[x][j].Contains('7') && positionPossibilities[x + 1][j].Contains('J'))
                    {
                        partnerY = j;
                        return true;
                    }
                    else if (mainBoard[x][j] != '-' || mainBoard[x + 1][j] != '-')
                    {
                        return false;
                    }
                }
            }
            else // From right to left
            {
                for (int j = y - 1; j >= 0; j--)
                {
                    if (positionPossibilities[x][j].Contains('F') && positionPossibilities[x + 1][j].Contains('L'))
                    {
                        partnerY = j;
                        return true;
                    }
                    else if (mainBoard[x][j] != '-' || mainBoard[x + 1][j] != '-')
                    {
                        return false;
                    }
                }
            }
            return false;
        }
    }
}
