using System.Net.NetworkInformation;
using AdventofCode2026.Utilities;

namespace AdventOfCode2026
{
    internal class Dec2PuzzlerSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            string program = PuzzleReader.GetPuzzleInput(2, test).First();

            string pathPart = "roygbv";

            int pos = 0;
            int dist = 0;

            for (int i = 0; i < program.Length; i++)
            {
                char next = program[i];
                int nextPos = pathPart.IndexOf(next);

                int d = nextPos - pos;
                
                if (d == 0)
                {
                    d = 6;
                }
                else if (d < 0)
                {
                    d += 6;
                }

                dist += d;

                pos = nextPos;
            }

            return dist.ToString();
        }

        public string SolvePartTwo(bool test)
        {
            string program = PuzzleReader.GetPuzzleInput(2, test).First();

            string pathPart = "roygbv";

            int pos = 0;
            int dist = 0;

            while (program.Length > 0)
            {
                int d = 6;
                
                char current = pathPart[pos];

                int currIndex = program.IndexOf(current);
                while (currIndex < 0)
                {
                    d--;
                    pos--;
                    if (pos < 0)
                    {
                        pos = 5;
                    }

                    current = pathPart[pos];
                    currIndex = program.IndexOf(current);
                }

                dist += d;

                program = program.Remove(currIndex, 1);
            }

            return dist.ToString();
        }
    }
}
