using System.Text;
using System.Text.RegularExpressions;
using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec5PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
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
            for (int i = 1; i <= 3; i++)
            {
                foreach (List<string> presses in GetAllCombinations(buttons, i))
                {
                    int x = 0;
                    foreach (string press in presses)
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
                                x = Int32.Parse($"{x}{val}");
                            }
                        }
                        else if (press.StartsWith("*"))
                        {
                            int mult = Int32.Parse(press.Substring(1));
                            x *= mult;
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
                            x = DecToOct(x);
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
                    }

                    set.Add(x);
                }
            }

            return set.Sum().ToString();
        }

        public string SolvePartTwo(bool test)
        {
            throw new NotImplementedException();
        }

        private static int DecToOct(int n)
        {
            if (n == 0)
            {
                return 0;
            }

            var sb = new StringBuilder();

            int m = 1;
            while (m < n)
            {
                m *= 8;
            }

            while (n > 0)
            {
                (int quot, int rem) = Math.DivRem(n, m);

                if (quot != 0)
                {
                    sb.Append(quot);
                }

                n = rem;
                m /= 8;
            }

            return Int32.Parse(sb.ToString());
        }

        private static IEnumerable<List<string>> GetAllCombinations(List<string> items, int n)
        {
            if (n == 1)
            {
                foreach (string item in items)
                {
                    var l = new List<string>();
                    l.Add(item);
                    yield return l;
                }
            }
            else
            {
                foreach (string item in items)
                {
                    foreach (List<string> l in GetAllCombinations(items, n - 1))
                    {
                        l.Insert(0, item);
                        yield return l;
                    }
                }
            }
        }
    }
}
