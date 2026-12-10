using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using AdventofCode2026.Utilities;

namespace AdventOfCode2026.Solutions
{
    internal class Dec7PuzzleSolver : IPuzzleSolver
    {
        private static string reg = @"(\d+),(\d+)";
        private static Regex regex = new Regex(reg);

        public string SolvePartOne(bool test)
        {
            var locationInstructions = new List<LocationInstruction>();

            foreach (string line in PuzzleReader.GetPuzzleInput(7, test))
            {
                locationInstructions.Add(ParseInstruction(line));
            }

            (int, int) location = FindLocation("SHOVEL", locationInstructions);

            return $"{location.Item1},{location.Item2}";
        }

        public string SolvePartTwo(bool test)
        {
            throw new NotImplementedException();
        }

        private static (int, int) FindLocation(string location, List<LocationInstruction> instructions)
        {
            var start = instructions.First(i => i.Location == location);

            if (start is FromInstruction)
            {
                var fromInstr = start as FromInstruction;
                (int x, int y) = fromInstr.LocationCoordinates;
                (int sourceX, int sourceY) = FindLocation(fromInstr.FromLocation, instructions);
                return (sourceX + x, sourceY + y);
            }

            if (start is AtInstruction)
            {
                return ((AtInstruction)start).LocationCoordinates;
            }

            if (start is BetweenInstruction)
            {
                var betweenInstr = start as BetweenInstruction;
                (int x1, int y1) = FindLocation(betweenInstr.FirstLocation, instructions);
                (int x2, int y2) = FindLocation(betweenInstr.SecondLocation, instructions);

                int minX = Math.Min(x1, x2);
                int maxX = Math.Max(x1, x2);

                int deltaX = (maxX - minX)/2;

                int minY = Math.Min(y1, y2);
                int maxY = Math.Max(y1, y2);

                int deltaY = (maxY - minY)/2;

                return (minX + deltaX, minY + deltaY);
            }

            throw new ArgumentException($"Do not know how to process {start.GetType()}.");
        }

        private static LocationInstruction ParseInstruction(string instruction)
        {
            var atRegex = new Regex(@"([A-Z]+) is at (\d+),(\d+)");
            var fromRegex = new Regex(@"([A-Z]+) is ([+-])(\d+),([+-])(\d+) from ([A-Z]+)");
            var betweenRegex = new Regex(@"([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");

            var match = atRegex.Match(instruction);

            if (match.Success)
            {
                return new AtInstruction
                {
                    Location = match.Groups[1].Value,
                    LocationCoordinates = (Int32.Parse(match.Groups[2].Value), (Int32.Parse(match.Groups[3].Value)))
                };
            }

            match = fromRegex.Match(instruction);
            if (match.Success)
            {
                int mul1 = match.Groups[2].Value == "-" ? -1 : 1;
                int mul2 = match.Groups[4].Value == "-" ? -1 : 1;

                return new FromInstruction
                {
                    Location = match.Groups[1].Value,
                    LocationCoordinates = (mul1 * Int32.Parse(match.Groups[3].Value), mul2 * Int32.Parse(match.Groups[5].Value)),
                    FromLocation = match.Groups[6].Value
                };
            }

            match = betweenRegex.Match(instruction);
            if (match.Success)
            {
                return new BetweenInstruction
                {
                    Location = match.Groups[1].Value,
                    FirstLocation = match.Groups[2].Value,
                    SecondLocation = match.Groups[3].Value
                };
            }

            throw new ArgumentException($"Could not parse {instruction}.");
        }

        private static string Solve(bool test, bool isPartTwo)
        {
            var locationInstructions = new List<LocationInstruction>();

            foreach (string line in PuzzleReader.GetPuzzleInput(7, test))
            {
                locationInstructions.Add(ParseInstruction(line));
            }

            string start = isPartTwo ? "X" : "SHOVEL";
            (int, int) location = FindLocation(start, locationInstructions);

            return $"{location.Item1},{location.Item2}";
        }
    }

    internal abstract class LocationInstruction 
    { 
        public string Location { get; set; }
    } 

    internal class AtInstruction : LocationInstruction
    {
        public (int, int) LocationCoordinates { get; set; }
    }

    internal class FromInstruction : AtInstruction
    {
        public string FromLocation { get; set; }
    }

    internal class BetweenInstruction : LocationInstruction
    {
        public string FirstLocation { get; set; }

        public string SecondLocation { get; set; }
    }
}
