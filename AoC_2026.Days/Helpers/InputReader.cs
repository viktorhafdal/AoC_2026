namespace AoC_2026.Days.Helpers
{
    internal static class InputReader
    {
        internal static string ReadInputToString(string adventDay, bool isTest = false)
        {
            var relativeInputFolderPath = $"../../../Input/";
            var fileName = isTest
                ? $"{adventDay}_test_input.txt"
                : $"{adventDay}_input.txt";

            var inputFilePath = Path.Join
            (
                relativeInputFolderPath,
                fileName
            );

            return File.ReadAllText(inputFilePath);
        }
    }
}
