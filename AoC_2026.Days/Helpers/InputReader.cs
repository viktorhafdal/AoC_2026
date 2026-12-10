namespace AoC_2026.Days.Helpers
{
    internal static class InputReader
    {
        internal static string ReadInputToString(string adventDay, bool isTest = false)
            => File.ReadAllText(ProvideFilePathLocation(adventDay, isTest));

        internal static string ProvideFilePathLocation(string adventDay, bool isTest = false)
        {
            var fileName = isTest
                ? $"{adventDay}_test_input.txt"
                : $"{adventDay}_input.txt";

            var rootPath = Path
                .Join
                (
                    AppContext.BaseDirectory,
                    "Input",
                    fileName
                );

            return rootPath;
        }
    }
}
