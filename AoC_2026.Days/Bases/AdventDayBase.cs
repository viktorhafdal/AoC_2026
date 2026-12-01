using AoC_2026.Days.Helpers;

namespace AoC_2026.Days.Bases
{
    public abstract class AdventDayBase
    {
        public abstract string AdventDay { get; }
        public string TestFileInput => InputReader.ReadInputToString(AdventDay, true);
        public string FileInput => InputReader.ReadInputToString(AdventDay);
    }
}
