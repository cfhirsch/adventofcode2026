using System.Reflection.PortableExecutable;
using System.Text.Json.Serialization;
using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec9PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            return "NotSolved";

            var lines = PuzzleReader.GetPuzzleInput(9, test).ToList();
            
            int numRows = lines.Count;
            int numCols = lines[0].Length;

            var map = new char[numRows, numCols];

            for (int i = 0; i < numRows; i++)
            {
                for (int j = 0; j < numCols; j++)
                {
                    map[i, j] = lines[i][j];
                }
            }

            bool cont = true;
            while (cont)
            {
                cont = false;
                
                for (int i = 0; i < numRows; i++)
                {
                    for (int j = 0; j < numCols; j++)
                    {
                        if (map[i, j] != '.')
                        {
                            continue;
                        }

                        // Top left corner.
                        if (i == 0 && j == 0)
                        {
                            map[i, j] = 'F';
                            cont = true;
                            continue;
                        }

                        // Top right corner.
                        if (i == 0 && j == numCols - 1)
                        {
                            map[i, j] = '7';
                            cont = true;
                            continue;
                        }

                        // Bottom left corner.
                        if (i == numRows - 1 && j == 0)
                        {
                            map[i, j] = 'L';
                            cont = true;
                            continue;
                        }

                        // Bottom right corner.
                        if (i == numRows - 1 && j == numCols - 1)
                        {
                            map[i, j] = 'J';
                            cont = true;
                            continue;
                        }

                        var neighbors = GetPotentialNeighboringTraces(map, i, j).ToList();

                        var above = neighbors.FirstOrDefault(n => n.Direction == Direction.Above);
                        var right = neighbors.FirstOrDefault(n => n.Direction == Direction.Right);
                        var below = neighbors.FirstOrDefault(n => n.Direction == Direction.Below);
                        var left = neighbors.FirstOrDefault(n => n.Direction == Direction.Left);

                        int existCount = new[] { above, right, below, left }.Where(x => x != null).Count();

                        if (existCount == 2)
                        {
                            if (above != null && below != null)
                            {
                                map[i, j] = '|';
                                cont = true;
                            }

                            if (above != null && right != null)
                            {
                                map[i, j] = 'L';
                                cont = true;
                            }

                            if (above != null && left != null)
                            {
                                map[i, j] = 'J';
                                cont = true;
                            }

                            if (right != null && below != null)
                            {
                                map[i, j] = 'F';
                                cont = true;
                            }

                            if (right != null && left != null)
                            {
                                map[i, j] = '-';
                                cont = true;
                            }

                            if (below != null && left != null)
                            {
                                map[i, j] = '7';
                                cont = true;
                            }
                        }
                        else
                        {
                            if (above != null && below != null)
                            {
                                if (ConnectsBelow(above.Value) && ConnectsAbove(below.Value))
                                {
                                    map[i, j] = '|';
                                    cont = true;
                                }
                            }

                            if (above != null && right != null)
                            {
                                if (ConnectsBelow(above.Value) && ConnectsLeft(right.Value))
                                {
                                    map[i, j] = 'L';
                                    cont = true;
                                }
                            }

                            if (above != null && left != null)
                            {
                                if (ConnectsBelow(above.Value) && ConnectsRight(left.Value))
                                {
                                    map[i, j] = 'J';
                                    cont = true;
                                }
                            }

                            if (right != null && below != null)
                            {
                                if (ConnectsLeft(right.Value) && ConnectsAbove(below.Value))
                                {
                                    map[i, j] = 'F';
                                    cont = true;
                                }
                            }

                            if (right != null && left != null)
                            {
                                if (ConnectsLeft(right.Value) && ConnectsRight(left.Value))
                                {
                                    map[i, j] = '-';
                                    cont = true;
                                }
                            }

                            if (below != null && left != null)
                            {
                                if (ConnectsAbove(below.Value) && ConnectsRight(left.Value))
                                {
                                    map[i, j] = '7';
                                    cont = true;
                                }
                            }
                        }
                    }
                }

                PrintMap(map);
            }

            int cost = 0;
            for (int i = 0; i < numRows; i++)
            {
                for (int j = 0; j < numCols; j++)
                {
                    if (map[i, j] == '.' || map[i,j] == '#')
                    {
                        continue;
                    }

                    int baseCost = 1;
                    switch (map[i,j])
                    {
                        case '|':
                            baseCost = 2;
                            break;

                        case '-':
                            baseCost = 3;
                            break;

                        case 'F':
                            baseCost = 5;
                            break;

                        case '7':
                            baseCost = 7;
                            break;

                        case 'L':
                            baseCost = 11;
                            break;

                        case 'J':
                            baseCost += 13;
                            break;

                        default:
                            throw new ArgumentException($"Unexpected value {map[i, j]}.");
                    }

                    cost += baseCost * (1 + i + (j * 1000));
                }
            }

            return cost.ToString();
        }

        public string SolvePartTwo(bool test)
        {
            throw new NotImplementedException();
        }

        private static bool ConnectsAbove(char val)
        {
            return val == '|' || val == 'L' || val == 'J';
        }

        private static bool ConnectsBelow(char val)
        {
            return val == '|' || val == 'F' || val == '7';
        }

        private static bool ConnectsRight(char val)
        {
            return val == '-' || val == 'F' || val == 'L';
        }

        private static bool ConnectsLeft(char val)
        {
            return val == '-' || val == '7' || val == 'J';
        }

        private IEnumerable<Neighbor> GetPotentialNeighboringTraces(char[,] map, int i, int j)
        {
            if (i > 0 && map[i - 1, j] != '#')
            {
                yield return new Neighbor(Direction.Above, map[i - 1, j]);
            }

            if (i < map.GetLength(0) - 1 && map[i + 1, j] != '#')
            {
                yield return new Neighbor(Direction.Below, map[i + 1, j]);
            }

            if (j > 0 && map[i, j - 1] != '#')
            {
                yield return new Neighbor(Direction.Left, map[i, j - 1]);
            }

            if (j < map.GetLength(1) - 1 && map[i, j + 1] != '#')
            {
                yield return new Neighbor(Direction.Right, map[i, j + 1]);
            }
        }

        private static void PrintMap(char[,] map)
        {
            int numRows = map.GetLength(0);
            int numCols = map.GetLength(1);
            for (int i = 0; i < numRows; i++)
            {
                for (int j = 0; j < numCols; j++)
                {
                    Console.Write(map[i, j]);
                }

                Console.WriteLine();
            }
        }
    }

    internal class Neighbor
    {
        public Neighbor(Direction direction, char val)
        {
            this.Direction = direction;
            this.Value = val;
        }

        public Direction Direction { get; set; }

        public char Value { get; set; }
    }

    internal enum Direction
    {
        Above,
        Below,
        Left,
        Right
    }
}
