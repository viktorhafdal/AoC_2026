using AoC_2026.Days.Days;

namespace AoC_2026.Tests;

public class Day1Tests
{
    private Day1 _day1 = new Day1();

    [Test]
    public void CanPassPart1TestFileInput()
    {
        var part1Result = _day1.Part1(_day1.TestFileInput);
        var expectedResult = 186276;

        Assert.IsTrue(part1Result == expectedResult);
    }

    [Test]
    public void CanPassPart2TestFileInput()
    {
        var part2Result = _day1.Part2(_day1.TestFileInput);
        var expectedResult = 193050;

        Assert.IsTrue(part2Result == expectedResult);
    }
}
