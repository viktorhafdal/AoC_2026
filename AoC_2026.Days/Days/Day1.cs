using AoC_2026.Days.Bases;
using AoC_2026.Days.Interfaces;

namespace AoC_2026.Days.Days
{
    public class Day1 : AdventDayBase, IAdventDay
    {
        public override string AdventDay => "day1";

        public void Run()
        {
            Part1(FileInput);
            Part2(FileInput);
        }

        public int Part1(string input)
        {
            var seen = NormalizeAndCountInput(input);

            var sorted = seen.ToList();
            sorted.Sort((x, y) => x.Value.CompareTo(y.Value));

            var topThree = sorted
                .TakeLast(3)
                .Select(x => x.Key)
                .ToList();

            var result = topThree[0] * topThree[1] * topThree[2];

            return result;
        }

        public int Part2(string input)
        {
            var seen = NormalizeAndCountInput(input);

            var sorted = seen.ToList();
            sorted.Sort((x, y) => x.Value.CompareTo(y.Value));

            var bottomThree = sorted
                .Take(3)
                .Select(x => x.Key)
                .ToList();

            var result = bottomThree[0] * bottomThree[1] * bottomThree[2];

            return result;
        }

        private static Dictionary<int, int> NormalizeAndCountInput(string input)
        {
            var normalizedInput = input
                .ReplaceLineEndings("\n")
                .TrimEnd()
                .Split("\n");

            var seen = new Dictionary<int, int>();
            var nan = new List<string>();

            foreach (var i in normalizedInput)
            {
                if (!int.TryParse(i, out var value))
                    nan.Add(i);

                if (!seen.ContainsKey(value))
                {
                    seen.Add(value, 1);
                    continue;
                }

                seen[value]++;
            }

            return seen;
        }
    }
}