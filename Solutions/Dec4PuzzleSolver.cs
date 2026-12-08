using System.Text;
using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec4PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            int sum = 0;
            foreach (string line in PuzzleReader.GetPuzzleInput(4, test))
            {
                sum += FindMinimalInstructions(line);
            }

            return sum.ToString();
        }

        public string SolvePartTwo(bool test)
        {
            /*var sb = new StringBuilder();
            foreach (string line in PuzzleReader.GetPuzzleInput(4, test))
            {
                sb.Append(line);
            }

            int sum = FindMinimalInstructions(sb.ToString()); 

            return sum.ToString();*/
            return "not solved";
        }

        private static int FindMinimalInstructions(string line)
        {
            const string possibilities = "roygbv";

            var queue = new Queue<string>();

            queue.Enqueue(string.Empty);

            while (queue.Count > 0)
            {
                string candidate = queue.Dequeue();
                if (Generates(candidate, line))
                {
                    return candidate.Length;
                }
                else
                {
                    char ch = line[candidate.Length];
                    if (ch == '?')
                    {
                        foreach (char c in possibilities)
                        {
                            queue.Enqueue($"{candidate}{c}");
                        }
                    }
                    else
                    {
                        queue.Enqueue($"{candidate}{ch}");
                    }
                }
            }

            throw new Exception("Could not find instructions!");
        }

        private static bool Generates(string instructions, string barcode)
        {
            if (string.IsNullOrEmpty(instructions))
            {
                return false;
            }

            if (string.IsNullOrEmpty(barcode))
            {
                return true;
            }

            if (instructions.Length >= barcode.Length)
            {
                return Matches(instructions, barcode);
            }

            return (Matches(instructions, barcode) && Generates(instructions, barcode.Substring(instructions.Length)));
        }

        private static bool Matches(string expression, string value)
        {
            return Enumerable.Range(0, Math.Min(expression.Length, value.Length)).All(i => value[i] == '?' || expression[i] == value[i]);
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
