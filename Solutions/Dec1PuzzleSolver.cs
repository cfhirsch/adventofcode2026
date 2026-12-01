using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec1PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            IEnumerable<int> nums = PuzzleReader.GetPuzzleInput(1, test).Select(s => Int32.Parse(s));

            int result = nums.GroupBy(n => n).OrderByDescending(n => n.Count()).Take(3).Aggregate(1, (i, j) => i * j.Key);

            return result.ToString();
        }

        public string SolvePartTwo(bool test)
        {
            IEnumerable<int> nums = PuzzleReader.GetPuzzleInput(1, test).Select(s => Int32.Parse(s));

            int result = nums.GroupBy(n => n).OrderBy(n => n.Count()).Take(3).Aggregate(1, (i, j) => i * j.Key);

            return result.ToString();
        }
    }
}
