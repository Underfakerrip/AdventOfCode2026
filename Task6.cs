using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    internal class Day6
    {
        private static void SolveTask1()
        {
            string path = "";
            string[] lines = System.IO.File.ReadAllLines(path);
            List<Tuple<int, int>> connections = GetDictionaryConnections();
          
            // Find all lights on border
            Dictionary<int, List<int>> borderConnections = dictionaryConnections
                .Where(x => x.Value.Count() == 2)
                .ToDictionary();

            List<int> diagonalLights = new();

            // Find all diagonal lights starting from one corner and using its next neighbours
            int diagnonalLight = borderConnections.First(x => x.Value.Count() == 2).Key; // Any corner light

            int firstPartnerLight = borderConnections[diagnonalLight][0]; // Light on one side of the corner light
            int secondPartnerLight = borderConnections[diagnonalLight][1]; // The light on the other side of the corner

            while (true)
            {
                // Find shared light (both lights share one neighbour light (excluding the previous corner light) which must be on the diagonal as well) 
                diagnonalLight = dictionaryConnections[firstPartnerLight]
                    .First(x => dictionaryConnections[secondPartnerLight].Contains(x) && x != diagnonalLight);
                diagonalLights.Add(diagnonalLight); 
                
                // Find The partners (the lights next to diagonal light except the previous 'neighbours')
                List<int> partners = dictionaryConnections[diagnonalLight]
                    .Where(x => x != firstPartnerLight && x != secondPartnerLight)
                    .ToList();
                
                if (partners.Count() == 0)
                {
                    break;
                }
                else
                {
                    firstPartnerLight = partners[0];
                    secondPartnerLight = partners[1];
                }
            }

            // The light in the middle of the diagonal lights is the correct one
            System.Console.WriteLine(diagonalLights[(diagonalLights.Count()-1)/2]);
        }
      
        private static void SolveTask2()
        {
            Tuple<int, int> firstCoordinate = new Tuple<int, int>(47, 30);
            Tuple<int, int> secondCoordinate = new Tuple<int, int>(29, 59);
            Tuple<int, int> thirdCoordinate = new Tuple<int, int>(56, 35);
            
            Dictionary<int, List<int>> dictionaryConnections =  GetDictionaryConnections();

            Dictionary<int, Tuple<int, int>> lightsWithCoordinates = GetLightsWithCoordinates(); // Add coordinates based on (0,0) as origin to each light

            /** using the coordinate system: Create all possible coordinate systems (rotations and flipped + all rotations) **/

            Dictionary<int, Tuple<int, int>>[] allPossibleSystems = new Dictionary<int, Tuple<int, int>>[8]; // Four options for rotations and another four after being flipped

            // Rotations (note: all coordinate rotations for (x,y) can be represented as: (y,-x), (x,-y) and (-y,-x))
            allPossibleSystems[0] = lightsWithCoordinates; // The first one from above
            allPossibleSystems[1] = lightsWithCoordinates.ToDictionary(x => x.Key, x => new Tuple<int, int>(x.Value.Item2, x.Value.Item1 * -1)); // Rotate by 90° clockwise
            allPossibleSystems[2] = lightsWithCoordinates.ToDictionary(x => x.Key, x => new Tuple<int, int>(x.Value.Item1, x.Value.Item2 * -1)); // Rotate by 180° clockwise
            allPossibleSystems[3] = lightsWithCoordinates.ToDictionary(x => x.Key, x => new Tuple<int, int>(x.Value.Item2 * -1, x.Value.Item1 * -1)); // Rotate by 270° clockwise

            // Flip the first coordinate system and rotate it as well
            // The axis in the middle is needed as the axis of reflection
            int numberOfElemts = lightsWithCoordinates.Count();
            int axisColumn = (int)(Math.Sqrt(numberOfElemts) / 2); // As the coordinate system is a square, the number of columns should be the sqare root of the number of elements
            allPossibleSystems[4] = lightsWithCoordinates // Flipping based on original one
                .ToDictionary(x => x.Key, 
                    x => new Tuple<int, int>(x.Value.Item1 > axisColumn ? axisColumn - Math.Abs(axisColumn - x.Value.Item1) : axisColumn + Math.Abs(axisColumn - x.Value.Item1), 
                    x.Value.Item2));
            allPossibleSystems[5] = allPossibleSystems[4].ToDictionary(x => x.Key, x => new Tuple<int, int>(x.Value.Item2, x.Value.Item1 * -1)); // Rotate flipped one by 90° clockwise
            allPossibleSystems[6] = allPossibleSystems[4].ToDictionary(x => x.Key, x => new Tuple<int, int>(x.Value.Item1, x.Value.Item2 * -1)); // Rotate flipped one by 180° clockwise
            allPossibleSystems[7] = allPossibleSystems[4].ToDictionary(x => x.Key, x => new Tuple<int, int>(x.Value.Item2 * -1, x.Value.Item1 * -1)); // Rotate flipped one by 270° clockwise

            /** For each coordinate system: Check if the coordinates align with the required reference values (all should have the same distances) **/ 
          
            foreach (var coordinateSystem in allPossibleSystems)
            {
                // 1, 2 and 3 are for the lights
                Tuple<int, int> number1Coordinates = coordinateSystem[1];
                Tuple<int, int> number2Coordinates = coordinateSystem[2];
                Tuple<int, int> number3Coordinates = coordinateSystem[3];

                // Calculate the differences from each coordinate value x and y to the reference coordinate from the description
                int currentDifferenceFirstX = Math.Abs(number1Coordinates.Item1 - firstCoordinate.Item1);
                int currentDifferenceFirstY = Math.Abs(number1Coordinates.Item2 - firstCoordinate.Item2);

                int currentDifferenceSecondX = Math.Abs(number2Coordinates.Item1 - secondCoordinate.Item1);
                int currentDifferenceSecondY = Math.Abs(number2Coordinates.Item2 - secondCoordinate.Item2);

                int currentDifferenceThirdX = Math.Abs(number3Coordinates.Item1 - thirdCoordinate.Item1);
                int currentDifferenceThirdY = Math.Abs(number3Coordinates.Item2 - thirdCoordinate.Item2);

                if (currentDifferenceFirstX == currentDifferenceSecondX && currentDifferenceSecondX == currentDifferenceThirdX && 
                    currentDifferenceFirstY == currentDifferenceSecondY && currentDifferenceSecondY == currentDifferenceThirdY)
                {
                    // Add or subtract the distance to the 2026 coordinate
                    int x = firstCoordinate.Item1 > number1Coordinates.Item1 ? coordinateSystem[2026].Item1 + currentDifferenceFirstX : coordinateSystem[2026].Item1 - currentDifferenceFirstX;
                    int y = firstCoordinate.Item2 > number1Coordinates.Item2 ? coordinateSystem[2026].Item2 + currentDifferenceFirstY : coordinateSystem[2026].Item2 - currentDifferenceFirstY;
                    System.Console.WriteLine($"{x},{y}");
                    break;
                }
            }

        }

        /** Get all lights and their coordinates if we use (0,0) as the origin **/
        private static Dictionary<int, Tuple<int, int>> GetLightsWithCoordinates(Dictionary<int, List<int>> dictionaryConnections)
        {
            // Find all lights on border
            Dictionary<int, List<int>> borderConnections = dictionaryConnections
                .Where(x => x.Value.Count() <= 3) // All non-border lights have four connections
                .ToDictionary();

            int currentLight = borderConnections.First(x => x.Value.Count() == 2).Key; // All corner lights have two connections. Take the first corner found
            
            Dictionary<int, Tuple<int, int>> lightsWithCoordinates = new();
            
            // First get 'bottom' lights to have a base for iterating (bottom could be any side of the square) 
            List<int> lightsOnBottomLine = new(){ currentLight };
            int neighbour = dictionaryConnections[currentLight][0]; // Pick one neighbour of the possible two (this only decides the direction of the 'bottom' line)
            lightsOnBottomLine.Add(neighbour);

            // Add all lights that are on the 'bottom' line
            while(borderConnections[neighbour].Count() == 3) // The last one to add is a corner light and therefore has only two connections
            {
                neighbour = borderConnections[neighbour].First(x => !lightsOnBottomLine.Contains(x) && borderConnections.ContainsKey(x));
                lightsOnBottomLine.Add(neighbour);
            }

            // Determine all coordinates. Each light from the bottom line marks a column
            // Determine the naxt element in the column by eliminating all other connections by checking if there were already checked or remember the neighbour on the other side
            Tuple<int, int> currentCoordinates = new Tuple<int, int>(-1,0); // -1 is only for the sake of the loop logic (incremented add the beginning)
            foreach(int lightOnBottomLine in lightsOnBottomLine.SkipLast(1).ToList()) // Skip the last one as it does not match thge neighbour logic
            {
                currentCoordinates = new Tuple<int, int>(currentCoordinates.Item1 + 1, 0);
                currentLight = lightOnBottomLine; 
                lightsWithCoordinates.Add(currentLight, new Tuple<int, int>(currentCoordinates.Item1, currentCoordinates.Item2)); // Add bottom light
                int sharedNeighbour = dictionaryConnections[currentLight]
                    .First(x => lightsOnBottomLine.Contains(x) && !lightsWithCoordinates.ContainsKey(x)); // For each bottom light, the neighbour should be one two but not already executed for coordinates 
                int oldLight = 0;
                do
                {
                    oldLight = currentLight;
                    currentLight = dictionaryConnections[currentLight].First(x => !lightsWithCoordinates.ContainsKey(x) && sharedNeighbour != x);
                    sharedNeighbour = dictionaryConnections[currentLight].First(x => oldLight != x && dictionaryConnections[sharedNeighbour].Contains(x));
                    currentCoordinates = new Tuple<int, int> (currentCoordinates.Item1, currentCoordinates.Item2 +1);
                    lightsWithCoordinates.Add(currentLight, new Tuple<int, int>(currentCoordinates.Item1, currentCoordinates.Item2));
                }
                while(dictionaryConnections[currentLight].Count() >= dictionaryConnections[oldLight].Count());
            }

            // The last column is missing as there is no neighbour column left, so add it manually
            currentCoordinates = new Tuple<int, int>(currentCoordinates.Item1 + 1, 0);
            currentLight = lightsOnBottomLine.Last(); // The last light in the bottom line
            lightsWithCoordinates.Add(currentLight, new Tuple<int, int>(currentCoordinates.Item1, currentCoordinates.Item2));
            // While there is no light left
            while(dictionaryConnections[currentLight].Any(x => !lightsWithCoordinates.ContainsKey(x)))
            {
                currentLight = dictionaryConnections[currentLight].First(x => !lightsWithCoordinates.ContainsKey(x));
                currentCoordinates = new Tuple<int, int> (currentCoordinates.Item1, currentCoordinates.Item2 +1);
                lightsWithCoordinates.Add(currentLight, new Tuple<int, int>(currentCoordinates.Item1, currentCoordinates.Item2));
            }
            return lightsWithCoordinates;
        }

        // Gets the lights and their coordinates using dictionary (key = light, value = coordinate (Tuple))
        private static Dictionary<int, List<int>> GetDictionaryConnections()
        {
            string path = "";
            string[] lines = System.IO.File.ReadAllLines(path);
            List<Tuple<int, int>> connections = new();
            foreach(string line in lines)
            {
              string[] parts = line.Split("-");            
              int firstIndex = int.Parse(parts[0]);
              foreach(string item in parts[1].Split(","))
              {
                  int partnerIndex = int.Parse(item);
                  // Add lights based on the smaller number to ensure uniqueness
                  if (firstIndex < partnerIndex && !connections.Any(x => x.Item1 == firstIndex && x.Item2 == partnerIndex))
                  {
                      connections.Add(new Tuple<int, int>(firstIndex, partnerIndex));
                  }
                  else if(!connections.Any(x => x.Item1 == firstIndex && x.Item2 == partnerIndex))
                  {
                      connections.Add(new Tuple<int, int>(partnerIndex, firstIndex));
                  }          
              }
            }
        }

        // Mirror connections to get all connections from mirrored perspective (a conected with b is the same as b connected with a)
        // Use the list to create a complete disctionary
        return connections
            .Select(x => new Tuple<int, int>(x.Item2, x.Item1)) // mirror
            .Concat(connections) // use both the mirrored and original connections
            .GroupBy(x => x.Item1)
            .ToDictionary(x => x.Key, x => x.Select(y => y.Item2).ToList());
        }
    }
}
