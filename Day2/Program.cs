using static Helpers.Helpers;

#if DEBUG
using System.Diagnostics;


const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var file = File.ReadAllText(inputPath);

const string pattern = "roygbv";
var partOneResult = 0;
var partTwoResult = 0;

var counts = pattern.ToDictionary(col => col, _ => 0);

foreach (var instr in file)
{
    counts[instr]++;
    var currentIndex = partOneResult%pattern.Length;
    var targetIndex = pattern.IndexOf(instr);
    if (targetIndex == -1) throw new Exception($"Incorrect instruction {instr}");
    var offset =  targetIndex - currentIndex;
    if (offset <= 0)
        offset += pattern.Length;
    partOneResult += offset;
}

{
    var currentIndex = 0;
    char CurrentTarget() => pattern[currentIndex];
    
    while (true)
    {
        if (counts[CurrentTarget()] > 0)
        {
            counts[CurrentTarget()]--;
            partTwoResult += pattern.Length;
        }
        else
        {
            if (!counts.Values.Any(v => v > 0)) break;
            var deltaIndex = 0;
            while (counts[CurrentTarget()] <= 0)
            {
                currentIndex--;
                currentIndex = Mod(currentIndex, pattern.Length);
                deltaIndex++;
            }
            counts[CurrentTarget()]--;
            partTwoResult += pattern.Length-deltaIndex;
        }
    }
}

#if DEBUG
Debug.Assert(partOneResult == 16, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 103, $"Incorrect result {partTwoResult}");
#endif
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");