using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec6PuzzleSolver : IPuzzleSolver
    {
        public string SolvePartOne(bool test)
        {
            // Contruct the graph.
            var g = new Graph();
            foreach (string line in PuzzleReader.GetPuzzleInput(6, test))
            {
                string[] parts = line.Split('-');

                int vertex = Int32.Parse(parts[0]);

                if (!g.Vertices.Contains(vertex))
                {
                    g.Vertices.Add(vertex);
                }

                string[] connections = parts[1].Split(',');
                foreach (string connection in connections)
                {
                    int w = Int32.Parse(connection);
                    if (!g.Vertices.Contains(w))
                    {
                        g.Vertices.Add(w);
                    }

                    g.Edges.Add((vertex, Int32.Parse(connection)));
                }
            }

            var interior = g.Vertices.Where(v => g.Degree(v) == 4);

            int midDistance = ((int)Math.Sqrt(g.Vertices.Count()) - 1)/2;

            int interiorCount = interior.Count();

            string answer = "NotFound";
            int lookedAt = 0;

            foreach (int v in interior)
            {
                var edgeVerticeDistances = new List<int>();
                foreach ((int v1, int v2) in g.Edges.Where(e => e.Item1 == v || e.Item2 == v))
                {
                    int current = (v == v1) ? v2 : v1;
                    
                    // Do a shortest path search to edge vertices.
                    var queue = new Queue<(int, int)>();
                    var visited = new HashSet<int>();

                    queue.Enqueue((current, 1));
                    visited.Add(v);
                    
                    bool keepGoing = true;
                    while (queue.Count > 0)
                    {
                        (current, int distance) = queue.Dequeue();

                        if (g.Degree(current) == 3)
                        {
                            if (distance != midDistance)
                            {
                                keepGoing = false;
                                break;
                            }

                            // We've hit an edge node.
                            edgeVerticeDistances.Add(distance);
                            break;
                        }

                        foreach ((int v3, int v4) in g.Edges.Where(e => e.Item1 == current || e.Item2 == current))
                        {
                            int next = (current == v3) ? v4 : v3;
                            if (!visited.Contains(next))
                            {
                                visited.Add(next);
                                queue.Enqueue((next, distance + 1));
                            }
                        }
                    }

                    if (!keepGoing)
                    {
                        break;
                    }
                }

                if (edgeVerticeDistances.Count() == 4 && edgeVerticeDistances.Distinct().Count() == 1)
                {
                    answer = v.ToString();
                }

                lookedAt++;
            }

            return answer;
        }

        public string SolvePartTwo(bool test)
        {
            throw new NotImplementedException();
        }

        private static IEnumerable<int> GetDistancesToEdge(Graph g, int v)
        {
            throw new NotImplementedException();
        }
    }

    internal class Graph
    {
        public Graph()
        {
            this.Vertices = new List<int>();
            this.Edges = new List<(int, int)>();
        }

        public List<int> Vertices { get; set; }

        public List<(int, int)> Edges { get; set; }

        public int Degree(int v)
        {
            return this.Edges.Count(e => e.Item1 == v || e.Item2 == v);
        }

        public bool Validate()
        {
            // All vertices have to be distinct.
            if (this.Vertices.Distinct().Count() != this.Vertices.Count)
            {
                return false;
            }

            // Each edge must contain vertices in this.Vertices.
            // There can be no loops.
            // Each edge must be distinct.
            var edgeSet = new HashSet<(int, int)>();
            foreach ((int u, int v) in this.Edges)
            {
                if (!this.Vertices.Contains(u) || !this.Vertices.Contains(v))
                {
                    return false;
                }

                if (u == v)
                {
                    return false;
                }

                (int, int) normalizedEdge = (Math.Min(u, v), Math.Max(u, v));
                if (edgeSet.Contains(normalizedEdge))
                {
                    return false;
                }

                edgeSet.Add(normalizedEdge);
            }

            return true;
        }
    }
}
