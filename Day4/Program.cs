using static Helpers.Helpers;

#if DEBUG
using System.Diagnostics;


const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var lines = File.ReadAllLines(inputPath);
var file = File.ReadAllText(inputPath);


var partOneResult = 0;
var partTwoResult = 0;

void PartOne(string line)
{
    for (var pl = 1; pl <= line.Length; pl++)
    {
        var valid = true;
        var pattern = new char?[pl];
        foreach (var (i, character) in line.Index())
        {
            if (character == '?') continue;
            var index = i % pl;
            if (pattern[index] != null && pattern[index] != character)
            {
                valid = false;
                break;
            }
            pattern[index] = character;
        }
        if (!valid) continue;
#if DEBUG
        Console.WriteLine($"Part 1: {line}: {new string(pattern.Select(p => p ?? '?').ToArray())}");
#endif
        partOneResult += pl;
        return;
    }
    throw new Exception($"Part 1: Couldn't find a pattern for {line}");
}

void PartTwo()
{
    var line = file.Replace("\n", string.Empty);
    for (var pl = 1; pl <= line.Length; pl++)
    {
        var valid = true;
        var pattern = new char?[pl];
        foreach (var (i, character) in line.Index())
        {
            if (character == '?') continue;
            var index = i % pl;
            if (pattern[index] != null && pattern[index] != character)
            {
                valid = false;
                break;
            }
            pattern[index] = character;
        }
        if (!valid) continue;
#if DEBUG
        Console.WriteLine($"Part 2: {line}: {new string(pattern.Select(p => p ?? '?').ToArray())}");
#endif
        partTwoResult += pl;
        return;
    }
    throw new Exception($"Part 2: Couldn't find a pattern for {line}");
}

foreach (var line in lines)
{
    PartOne(line);
}

PartTwo();

#if DEBUG
Debug.Assert(partOneResult == 31, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 16, $"Incorrect result {partTwoResult}");
#endif
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");