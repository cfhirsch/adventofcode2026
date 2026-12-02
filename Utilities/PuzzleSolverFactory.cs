using AdventOfCode2026;
using AdventOfCode2026.Solutions;

namespace AdventofCode2026.Utilities
{
    internal static class PuzzleSolverFactory
    {
        public static IPuzzleSolver GetPuzzleSolver(int day)
        {
            switch (day)
            {
                case 1:
                    return new Dec1PuzzleSolver();

                case 2:
                    return new Dec2PuzzlerSolver();

                default:
                    throw new ArgumentOutOfRangeException("day");
            }
        }
    }
}