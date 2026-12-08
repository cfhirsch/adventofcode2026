using System.Collections;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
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
            // Just return until I can figure out how to get this to run faster.
            return "N/A";

            List<string> lines = PuzzleReader.GetPuzzleInput(3, test).ToList();

            int numSquares = 0;

            var points = new List<Point>();

            for (int i = 0; i < lines.Count; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
                {
                    if (lines[i][j] == '#')
                    {
                        points.Add(new Point(i, j));
                    }
                }
            }

            // Generate list of line segments.
            var segments = new List<LineSegment>();
            for (int i = 0; i < points.Count; i++)
            {
                for (int j = i + 1; j < points.Count; j++)
                {
                    segments.Add(new LineSegment(points[i], points[j]));
                }
            }

            var visited = new HashSet<string>();
            
            int maxSquaredLength = (lines.Count * lines.Count) + (lines[0].Length * lines[0].Length);
            int numSegmentsProcessed = 0;

            for (int l = 1; l <= maxSquaredLength; l++)
            {
                var segmentsOfLengthl = segments.Where(s => SquareDistance(s.A, s.B) == l).ToList();

                if (segmentsOfLengthl.Count < 4)
                {
                    continue;
                }

                foreach (LineSegment segment in segmentsOfLengthl)
                {
                    foreach (string square in GetSquares(segment, segmentsOfLengthl))
                    {
                        if (!visited.Contains(square))
                        {
                            visited.Add(square);
                            numSquares++;
                        }
                    }
                }

                numSegmentsProcessed += segmentsOfLengthl.Count;

                //Console.SetCursorPosition(0, 10);
                //Console.Write($"Processed {numSegmentsProcessed} out of {segments.Count}.");
            }

            return numSquares.ToString();
        }

        private static IEnumerable<string> GetSquares(LineSegment s1, List<LineSegment> segments)
        {
            Point p1 = s1.A;
            Point p2 = s1.B;

            int length = SquareDistance(p1, p2);

            // Look for line segments that have p2 as an endpoint, are the same length as (p1, p2), 
            // and are perpendicular to (p1, p2).
            foreach (LineSegment s2 in segments.Where(s => (s.A.Equals(p2) || s.B.Equals(p2)) &&
                                                            ArePerpendicular(s, s1)))
            {
                Point p3 = s2.A.Equals(p2) ? s2.B : s2.A;
                // Now try to find a line segment s3 that has p3 as an endpoint, is of the same
                // length as s2, is perpendicular to s2, and is of square distance length from p1.

                foreach (LineSegment s3 in segments.Where(s => (s.A.Equals(p3) || s.B.Equals(p3)) &&
                                                         ArePerpendicular(s, s2)))
                {
                    Point p4 = s3.A.Equals(p3) ? s3.B : s3.A;
                    if (SquareDistance(p4, p1) == length)
                    {
                        var sorted = new[] { p1, p2, p3, p4 }.OrderBy(p => p.X).OrderBy(p => p.Y);
                        var sb = new StringBuilder();

                        foreach (Point pt in sorted)
                        {
                            sb.Append($"{pt},");
                        }

                        yield return sb.ToString();
                    }
                }
            }
        }

        private static bool ArePerpendicular(LineSegment s1, LineSegment s2)
        {
            // Compute direction vectors.
            Point p1 = new Point(s1.B.X - s1.A.X, s1.B.Y - s1.A.Y);
            Point p2 = new Point(s2.B.X - s2.A.X, s2.B.Y - s2.A.Y);

            // Compute dot product.
            int dotProduct = p1.X * p2.X + p1.Y * p2.Y;

            return (dotProduct == 0);
        }

        private static int SquareDistance(Point p1, Point p2)
        {
            int xDelta = p1.X - p2.X;
            int yDelta = p1.Y - p2.Y;

            return xDelta * xDelta + yDelta * yDelta;
        }
    }

    internal struct Point : IComparable<Point>, IEquatable<Point>
    {
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X;
        public int Y;

        public override string ToString()
        {
            return $"X = {this.X}, Y = {this.Y}";
        }

        public int CompareTo(Point other)
        {
            int result = this.X.CompareTo(other.X);

            if (result == 0)
            {
                return this.Y.CompareTo(other.Y);
            }

            return result;
        }

        public bool Equals(Point other)
        {
            return this.X == other.X && this.Y == other.Y;
        }
    }

    internal class LineSegment
    {
        public LineSegment(Point a, Point b)
        {
            this.A = a;
            this.B = b;
        }

        public Point A { get; private set; }

        public Point B { get; private set; }
    }
}
