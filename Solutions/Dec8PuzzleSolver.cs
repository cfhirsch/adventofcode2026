using System.Text;
using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec8PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            var lines = PuzzleReader.GetPuzzleInput(8, test).ToArray();
            string seed = lines[0].Split(" ")[1];
            int passwordStart = Int32.Parse(lines[1].Split(":")[1]);
            int passwordLength = Int32.Parse(lines[2].Split(":")[1]);

            string current = seed;
            int step = 1;
            while (current.Length < passwordStart + passwordLength)
            {
                string substr = current.Substring(step - 1, step);
                current = $"{current}{string.Join("", substr.Reverse().ToArray())}";
                step++;
            }

            return current.Substring(passwordStart - 1, passwordLength);

        }

        public string SolvePartTwo(bool test)
        {
            throw new NotImplementedException();
        }
    }
}
