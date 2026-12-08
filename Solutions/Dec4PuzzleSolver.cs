using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec4PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            const string possibilities = "roygbv";

            int sum = 0;
            foreach (string line in PuzzleReader.GetPuzzleInput(4, test))
            {
                bool foundMatch = false;
                for (int l = 1; l <= line.Length; l++)
                {
                    foreach (string candidate in GetAllStrings(possibilities, l))
                    {
                        if (Generates(candidate, line))
                        {
                            sum += l;
                            foundMatch = true;
                            break;
                        }
                    }

                    if (foundMatch)
                    {
                        break;
                    }
                }
            }

            return sum.ToString();
        }

        public string SolvePartTwo(bool test)
        {
            throw new NotImplementedException();
        }

        private static bool Generates(string instructions, string barcode)
        {
            int instrPos = 0;
            
            for (int i = 0; i < barcode.Length; i++)
            {
                if (barcode[i] != '?' && instructions[instrPos] != barcode[i])
                {
                    return false;
                }

                instrPos = (instrPos + 1) % instructions.Length;
            }

            return true;
        }

        private IEnumerable<string> GetAllStrings(string possibilities, int length)
        {
            if (length == 1)
            {
                foreach (char c in possibilities)
                {
                    yield return c.ToString();
                }
            }
            else
            {
                foreach (char c in possibilities)
                {
                    foreach (string item in GetAllStrings(possibilities, length - 1))
                    {
                        yield return $"{c}{item}";
                    }
                }
            }
        }
    }
}
