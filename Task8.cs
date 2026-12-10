using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    internal class Day8
    {
        private static void SolveTask1()
        {
            string path = "";
            string lines = File.ReadAllLines(path);
            string seed = lines[0].Substring(6);
            int passwordStart = Convert.ToInt32(lines[1].Substring(16));
            int passwordLength = Convert.ToInt32(lines[2].Substring(17));
            
            int step = 1;
            while (seed.Length < (passwordStart + passwordLength))
            {
                seed += new String(seed.Substring(step - 1, step).Reverse().ToArray());  // String manipulations suck but it will run fast enough
                step++;
            }
            
            System.Console.WriteLine(seed.Substring((int)passwordStart - 1, passwordLength));
        }
      
        private static void SolveTask2()
        {
            string path = "";
            string lines = File.ReadAllLines(path);
            string seed = lines[0].Substring(6);
            int seedLength = seed.Length;
            long passwordStart = Convert.ToInt64(lines[1].Substring(16));
            int passwordLength = Convert.ToInt32(lines[2].Substring(17));
           
            // Idea: 
            // Generated only as much characters as needed for the the last step (or two) 
            // We have to calculate the starting position in this these last two steps to find the password
            // We have to summarize n-times an incrementing number which is in sum the Gauß formular and there: 1/2 * n * (n+1)
            // What step is needed to reach the desired numbers of characters (at least passwordStart + passwordLength characters are needed)
            // seed.Length + 1/2 * (n²+n) = passwordStart + passwordLength <=> n²+n - 2 * (passwordStart + passwordLength - seed.Length) = 0 <=> -1/2 + sqrt(1/4 + 2*(passwordStart + passwordLength - seed.Length))
        
            // Ceiling is needed as we need the last step and integer cut would leave it out otherwise
            int numberOfSteps = Convert.ToInt32(Math.Ceiling(-0.5 + Math.Sqrt(1.0 / 4.0 + 2.0 * (passwordStart + passwordLength - seed.Length))));
        
            // Generate only as much characters as needed to create the last two steps (we skip all the step after reaching twice the amount of 'numberOfSteps' until he last two steps
            long position = seed.Length;
            StringBuilder strBuild = new StringBuilder(seed); // Too much string maniuplations therefore StringBuilder
        
            for (int i = 1; i <= numberOfSteps - 2; i++) // We won't reach to that end, it will break at the square of the number of steps in the else case
            {
                if (strBuild.Length < 2 * numberOfSteps)
                {
                    strBuild.Append(strBuild.ToString(i - 1, i).Reverse().ToArray());
                }
                else
                {
                    break;
                }
            }
        
            long newNumberOfSteps = numberOfSteps; // We will be out of integer bounds on next line, thus long is advisable

            // Remove all the elements coming from the steps before the last two (instead of n, we need to insert n-2 into the Gauß formular resulting in: 1/2 * (n²-3n+2)
            passwordStart = passwordStart - ((newNumberOfSteps * newNumberOfSteps - newNumberOfSteps * 3 + 2) / 2) - seedLength; // We also have to subtract the length of the seed as it move the starting position as well

            // Do the last two steps we would do to create the 100 trillion characters
            StringBuilder finalStrBuild = new StringBuilder();
            finalStrBuild.Append(strBuild.ToString(numberOfSteps - 2, numberOfSteps - 1).Reverse().ToArray());
            finalStrBuild.Append(strBuild.ToString(numberOfSteps-1, numberOfSteps).Reverse().ToArray());

            string solution = finalStrBuild.ToString((int)(passwordStart) - 1, passwordLength);
            Console.WriteLine(solution);
        }
    }
}
