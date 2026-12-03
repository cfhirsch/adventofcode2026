using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec3PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            List<string> lines = PuzzleReader.GetPuzzleInput(3, test).ToList();

            int numSquares = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
                {
                    if (lines[i][j] == '#')
                    {
                        // Count all squares that have the current position as top left corner.
                        for (int l = 1; l < lines[i].Length - j; l++)
                        {
                            if (i + l > lines.Count - 1)
                            {
                                // There aren't enough rows left in the grid.
                                continue;
                            }
                            
                            // Top right corner.
                            if (lines[i][j + l] != '#')
                            {
                                continue;
                            }

                            // Bottom left corner.
                            if (lines[i + l][j] != '#')
                            {
                                continue;
                            }

                            // Bottom right corner.
                            if (lines[i + l][j + l] != '#')
                            {
                                continue;
                            }

                            numSquares++;
                        }
                    }
                }
            }

            return numSquares.ToString();
        }

        public string SolvePartTwo(bool test)
        {
            throw new NotImplementedException();
        }
    }
}
