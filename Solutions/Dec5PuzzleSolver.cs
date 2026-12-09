using System.Text;
using System.Text.RegularExpressions;
using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec5PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            return Solve(test, isPartTwo: false);
        }

        public string SolvePartTwo(bool test)
        {
            return "NotSolved";
            //return Solve(test, isPartTwo: true);
        }

        private static int DecToOct(int n)
        {
            if (n == 0)
            {
                return 0;
            }

            var sb = new StringBuilder();

            int m = 1;
            while (m <= n)
            {
                m *= 8;
            }

            bool first = true;
            while (n > 0)
            {
                (int quot, int rem) = Math.DivRem(n, m);

                if (!first || quot != 0)
                {
                    sb.Append(quot);
                }

                n = rem;
                m /= 8;

                first = false;
            }

            return Int32.Parse(sb.ToString());
        }

        private static int EvaluatePress(int x, string press)
        {
            // appends A to the displayed value
            if (Int32.TryParse(press, out int val))
            {
                if (x == 0)
                {
                    x = val;
                }
                else
                {
                    string appResult = $"{x}{val}";
                    if (appResult.Length <= 4)
                    {
                        x = Int32.Parse(appResult);
                    }
                }
            }
            else if (press.StartsWith("*"))
            {
                int mult = Int32.Parse(press.Substring(1));

                var mulResult = x * mult;

                if (mulResult.ToString().Length <= 4)
                {
                    x = mulResult;
                }
            }
            else if (press.StartsWith("/"))
            {
                int div = Int32.Parse(press.Substring(1));
                x = (int)Math.Floor(x / (1.0 * div));
            }
            else if (press.Contains("->"))
            {
                string from = press.Substring(0, 1);
                string to = press.Substring(press.IndexOf("->") + 2);
                string xStr = x.ToString();
                xStr = xStr.Replace(from, to);
                x = Int32.Parse(xStr);
            }
            else if (press == "oct")
            {
                int oct = DecToOct(x);
                if (oct.ToString().Length <= 4)
                {
                    x = oct;
                }
            }
            else if (press == "bksp")
            {
                if (x != 0)
                {
                    string strVal = x.ToString();
                    if (strVal.Length == 1)
                    {
                        x = 0;
                    }
                    else
                    {
                        x = Int32.Parse(strVal.Substring(0, strVal.Length - 1));
                    }
                }
            }
            else
            {
                throw new ArgumentException($"Unexpected button {press}.");
            }

            return x;
        }

        private static string Solve(bool test, bool isPartTwo)
        {
            string buttonString = PuzzleReader.GetPuzzleInput(5, test).First();
            var buttons = new List<string>();

            int pos = 0;
            int start = buttonString.IndexOf("[");

            while (start > -1)
            {
                int end = buttonString.IndexOf("]", pos + 1);
                buttons.Add(buttonString.Substring(start + 1, end - start - 1));
                pos = end;
                start = buttonString.IndexOf("[", pos + 1);
            }

            var set = new HashSet<int>();
            set.Add(0);

            var newNumbers = new HashSet<int>();
            newNumbers.Add(0);

            int i = 1;

            while (Continue(isPartTwo, newNumbers, i))
            {
                var next = new HashSet<int>();
                foreach (int x in newNumbers)
                {
                    foreach (string press in buttons)
                    {
                        int result = EvaluatePress(x, press);
                        if (!set.Contains(result))
                        {
                            set.Add(result);
                            next.Add(result);
                        }
                    }
                }

                newNumbers = next;
                i++;
            }

            return set.Sum().ToString();
        }

        private static bool Continue(bool isPartTwo, HashSet<int> newNumbers, int i)
        {
            if (isPartTwo)
            {
                return newNumbers.Any();
            }

            return i <= 3;
        }
    }
}
