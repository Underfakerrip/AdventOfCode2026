using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Test
{
    public class Interval
    {
        public long Start { get; set; }
        public long End { get; set; }
    
        public Interval(long start, long end)
        {
            Start = start;
            End = end;
        }
    }

    public class AccStatement
    {
        /// <summary>
        /// Numercial value in statement
        /// </summary>
        public long X { get; set; }
        /// <summary>
        /// Subtraction or addition
        /// </summary>
        public bool Addition { get; set; }
        /// <summary>
        /// > or <
        /// </summary>
        public bool GreaterThan { get; set; }
        /// <summary>
        /// The value in the comparison if statement if existent (0 if not)
        /// </summary>
        public long ComparisonValue { get; set; }
    }

    internal class Day11
    {
        private static void SolveTask()
        {
            string path = "";
            string lines = File.ReadAllLines(path);
            
            // Read in each line as a statement
            // X is the numerical Value, Addition a plus or minus calculation,
            // GreaterThan and ComparisonValue contain the symbol and value, if existent; ComparisonValue = 0, if no comparison condition
            List<AccStatement> statements = lines
                .Select(l =>
                {
                    string statement = l.Split(" = ")[1];
            
                    string[] elements = statement.Split(" ");
                    bool addition = statement.StartsWith("acc");
                    long compareValue = 0;
                    bool greatherThan = false;
                    if (statement.Contains("if"))
                    {
                        compareValue = Convert.ToInt64(elements.Last());
                        greatherThan = elements[5] == ">";
                    }
                    return new AccStatement()
                    {
                        Addition = addition,
                        X = addition ? Convert.ToInt64(elements[2]) : Convert.ToInt64(elements[0]),
                        ComparisonValue = compareValue,
                        GreaterThan = greatherThan
                    };
                })
                .ToList();
            
            long location = 2026;
            
            foreach (AccStatement statement in statements)
            {
                if (statement.ComparisonValue == 0 || statement.GreaterThan && location > statement.ComparisonValue || !statement.GreaterThan && location < statement.ComparisonValue)
                {
                    if (statement.Addition) location += statement.X;
                    else location = statement.X - location;
                }
            }
            
            System.Console.WriteLine(location);
            
            // We want to go from end to start for part 2 => reverse statement order
            statements.Reverse();
            
            /************** Part 2 **************/
          
            /** 
             * Use mathematical intervals to define all possible numbers
             * Change those numbers, if there is a statement without condition (addition or subtraction of start and end)
             * For each interval: Check if it satisfies the condition (without the calculation of the statement).
             *    If yes: Remove them as they cannot be reached through this condition (they would be altered the calculation triggers). Keep those (completely or partially) breaking the condition.
             * Calcuclate the new start and end, if there is a condition. Add those new intervall parts matching the condition (completely or partially)
            **/
            
            long target = 2026;
            List<Interval> allIntervals = new() { new Interval(target, target) };
            
            foreach (AccStatement statement in statements)
            {
                if (statement.ComparisonValue == 0) // Simply do the math (no comparision condition)
                {
                    foreach (Interval interval in allIntervals)
                    {
                        Interval updatedInterval = GetUpdatedInterval(interval, statement);
                        interval.Start = updatedInterval.Start;
                        interval.End = updatedInterval.End;
                    }
                }
                else
                {
                    List<Interval> newIntervals = new();
                    foreach (Interval interval in allIntervals)
                    {
                        // Get the new interval (calculate the statement backwards)
                        Interval newInterval = GetUpdatedInterval(interval, statement);
            
                        // Update interval according to condition (keep only those mathcing the condition)
                        if (statement.GreaterThan) // if acc > xyz
                        {
                            if (newInterval.End > statement.ComparisonValue)
                            {
                                newIntervals.Add(GetConditionMatchingInterval(newInterval, statement));
                            }
                            // Keep the original interval values if they do not match the condition
                            if (interval.Start <= statement.ComparisonValue)
                            {
                                newIntervals.Add(GetConditionExcludingInterval(interval, statement));
                            }
                        }
                        else // if acc < xyz
                        {
                            if (newInterval.Start < statement.ComparisonValue)
                            {
                                newIntervals.Add(GetConditionMatchingInterval(newInterval, statement));
                            }
                            if (interval.End >= statement.ComparisonValue)
                            {
                                newIntervals.Add(GetConditionExcludingInterval(interval, statement));
                            }
                        }
                    }
                    MergeIntervals(newIntervals); // We need to merge as there would be too much intervals in the list, slowing the program down.
                    allIntervals = newIntervals;
                }
            }
    
            // Calculate all numbers within the resulting intervals
            long result = 0;
            foreach (Interval set in allIntervals)
            {
                result += set.End - set.Start + 1;
            }
            Console.WriteLine(result);
        }
  
         /// <summary>
         /// Calculates the new interval boundaries 
         /// </summary>
         private static Interval GetUpdatedInterval(Interval oldInterval, AccStatement statement)
         {
             long firstVal = statement.Addition ? oldInterval.Start - statement.X : statement.X - oldInterval.Start;
             long secondVal = statement.Addition ? oldInterval.End - statement.X : statement.X - oldInterval.End;
        
             // Be aware: When subtracting, numbers can change from positive to negative and thus change they order (the end becomes the start and the start the end)
             return new(firstVal < secondVal ? firstVal : secondVal, firstVal > secondVal ? firstVal : secondVal);
         }
        
        /// <summary>
        /// Updates the interval based on the macthing values according to the condition within the statement and returns it.
        /// </summary>
        static Interval GetConditionMatchingInterval(Interval interval, AccStatement statement)
        {
            if (statement.GreaterThan && interval.Start <= statement.ComparisonValue)
            {
                // Erhöhe den Start bis + 1 vom Value
                interval.Start = statement.ComparisonValue + 1;
            }
            if (!statement.GreaterThan && interval.End >= statement.ComparisonValue)
            {
                // Reduziere das Ende bis - 1 vom Value
                interval.End = statement.ComparisonValue - 1;
            }
            return interval;
        }
  
        /// <summary>
        /// Creates a new interval with those values not matching the condition
        /// </summary>
        static Interval GetConditionExcludingInterval(Interval interval, AccStatement statement)
        {
            Interval newInterval = new Interval(interval.Start, interval.End);
            if (statement.GreaterThan && interval.End > statement.ComparisonValue) // Gib mir alles <= comparison aus dem Interval
            {
                newInterval.End = statement.ComparisonValue;
            }
            if (!statement.GreaterThan && interval.Start < statement.ComparisonValue)
            {
                newInterval.Start = statement.ComparisonValue;
            }
            return newInterval;
        }
  
        /// <summary>
        /// Identifies overlappings or neighbourhoods and merges those intervals into one
        /// </summary>
        private static void MergeIntervals(List<Interval> allIntervals)
        {
            while (true)
            {
                // Check if there is an interval overlapping with another oor being neighbour
                Interval firstInterval = allIntervals
                    .FirstOrDefault(x => allIntervals.Any(y => x != y && ((x.Start - 1 <= y.End && x.Start - 1 >= y.Start) || (x.End + 1 >= y.Start && x.End + 1 <= y.End))));
                if (firstInterval == null)
                {
                    break;
                }
                else
                {
                    // Get the neighbour or overlapping interval
                    Interval secondInterval = allIntervals
                        .FirstOrDefault(x => x != firstInterval && ((firstInterval.Start - 1 <= x.End && firstInterval.Start - 1 >= x.Start) || (firstInterval.End + 1 >= x.Start && firstInterval.End + 1 <= x.End)))!;
                    // Merge both into the first
                    firstInterval.Start = firstInterval.Start < secondInterval.Start ? firstInterval.Start : secondInterval.Start;
                    firstInterval.End = firstInterval.End > secondInterval.End ? firstInterval.End : secondInterval.End;
                    // Remove the unnecessary second one
                    allIntervals.Remove(secondInterval);
                }
            }
        }
    }
}
