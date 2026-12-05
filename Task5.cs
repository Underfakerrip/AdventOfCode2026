using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    internal class Day5
    {
        private static void SolveTask1()
        {
            string path = "";
            string input = System.IO.File.ReadAllText(path);
            HashSet<int> results = new(); // Hashset to ignore duplicates

            // Use all digits and 'replace buttons' in first turn
            foreach(string button in buttons.Where(x => x.StartsWith("[0->") || 
                 (!x.Contains("*") && !x.Contains("/") && !x.Contains("oct") && !x.Contains("bksp") && !x.Contains("->"))))
            {
                int newDisplay = ApplyButton(0, button);
                results.Add(newDisplay);
                foreach(string secondButton in buttons)
                {
                    int secondDisplay = ApplyButton(newDisplay, secondButton); 
                    results.Add(secondDisplay);
                    
                    foreach(string thirdButton in buttons)
                    {
                        int thirdDisplay = ApplyButton(secondDisplay, thirdButton);
                        results.Add(thirdDisplay);
                    }
                }
            }
            System.Console.WriteLine(results.Sum());
        }
      
        private static void SolveTask2()
        {
            string path = "";
            string input = System.IO.File.ReadAllText(path);
            string[] buttons = input.Split(" ");

            HashSet<int> doneDisplays = new HashSet<int>(); // Remember all already checked displays
            List<int> todoDisplays = new(); // Fill in numbers/displays which could be reached and from which to check all buttons (add new display if new one found (not in doneDisplays))

            // Fill in todos with only buttons capable of changing '0'
            foreach(string button in buttons.Where(x => x.StartsWith("[0->") || 
                (!x.Contains("*") && !x.Contains("/") && !x.Contains("oct") && !x.Contains("bksp") && !x.Contains("->"))))
            {
                todoDisplays.Add(ApplyButton(0, button));
            }

            while(todoDisplays.Count > 0)
            {
                int display = todoDisplays[0];
                todoDisplays.RemoveAt(0);
                doneDisplays.Add(display);
                foreach(string button in buttons)
                {
                    int newDisplay = ApplyButton(display, button);
                    if (newDisplay <=  9999 && !doneDisplays.Contains(newDisplay))
                    {
                        todoDisplays.Add(newDisplay);
                    } 
                }
            }
            System.Console.WriteLine(doneDisplays.Sum());
        }

        private static int ApplyButton(int displayInt, string button)
        {
            string display = displayInt.ToString();
            if (button.Contains("oct"))
            {
                return int.Parse(Convert.ToString(displayInt, 8));;
            }
            else if (button.Contains("bksp"))
            {
                return int.Parse(display.Length > 1 ? display[0..^1] : "0");
            }
            else if (button.Contains("->"))
            {
                return int.Parse(display.Replace(button[1], button[4]));
            }
            else if(button.Contains("*"))
            {
                return int.Parse(display) * int.Parse(button[2].ToString());
            }
            else if (button.Contains("/"))
            {
                return int.Parse(display) / int.Parse(button[2].ToString());
            }
            else // Digit only
            {
                return int.Parse(display + button[1]);
            }
        }
    }
}
