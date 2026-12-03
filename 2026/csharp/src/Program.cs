using System;
using System.IO;

namespace AdventOfCode
{
    class Program
    {
        static void Main(string[] args)
        {
            bool debugTests = false;
            bool singleDay = false;
            string path = "../../inputs";
            //debugTests = true;
            string secondaryinput = "_2";
            secondaryinput = "";
            var firstDay = 1;
            var lastDay = 12;
            if (singleDay)
            {
                firstDay = lastDay;
            }
            for (int i = firstDay; i <= lastDay; i++)
            {
                IPuzzle puzzle = System.Reflection.Assembly.GetExecutingAssembly().CreateInstance(string.Format("AdventOfCode.Day{0}", i)) as IPuzzle;
                if (debugTests)
                {
                    path = "../../inputs.test";
                }
                var pathToCurrentInput = Path.Combine(
                        path,string.Format($"input{i.ToString("00")}{secondaryinput}.txt")
                    );
                if (Path.Exists(pathToCurrentInput))
                {
                    string[] puzzleInput = InputReader.ReadInput(pathToCurrentInput); 
                    if (puzzleInput.Length == 0 || puzzleInput[0] == "")
                    {
                        Console.WriteLine(string.Format("Input for day {0} is empty.", i));
                        continue;
                    }
                    string[] result = puzzle.Solve(puzzleInput);
                    Console.WriteLine(string.Format("Day {0} result:", i));
                    Console.WriteLine(string.Format("Part 1: {0}", result[0]));
                    Console.WriteLine(string.Format("Part 2: {0}", result[1]));
                    Console.WriteLine("\n");
                }
                else
                {
                    File.Create(pathToCurrentInput).Dispose();
                    Console.WriteLine(string.Format("Input for day {0} not created yet.", i));
                }
            }
        }
    }
}
