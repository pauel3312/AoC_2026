// See https://aka.ms/new-console-template for more information
#if DEBUG
using System.Diagnostics;


const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var file = File.ReadAllLines(inputPath);

var dct = new Dictionary<string, int>();
foreach (var line in file)
{
    if (!dct.TryAdd(line, 1))
        dct[line] += 1;
}

var firstThree = dct.Take(3).OrderBy(x => x.Value).ToList();
var lastThree = firstThree.OrderByDescending(x => x.Value).ToList();

foreach (var kvp in dct.Skip(3))
{
    if (kvp.Value <= firstThree[0].Value) continue;
    var i = 0;
    while (i < firstThree.Count - 1 && kvp.Value > firstThree[i + 1].Value)
    {
        firstThree[i] = firstThree[i + 1];
        i += 1;
    }
    firstThree[i] = kvp;
}

foreach (var kvp in dct.Skip(3))
{
    if (kvp.Value >= lastThree[0].Value) continue;
    var i = 0;
    while (i < lastThree.Count - 1 && kvp.Value < lastThree[i + 1].Value)
    {
        lastThree[i] = lastThree[i + 1];
        i += 1;
    }
    lastThree[i] = kvp;
}


var partOneResult = firstThree.Aggregate(1, (current, kvp) => current * int.Parse(kvp.Key));
var partTwoResult = lastThree.Aggregate(1, (current, kvp) => current * int.Parse(kvp.Key));

#if DEBUG
Debug.Assert(partOneResult == 186276, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 193050, $"Incorrect result {partTwoResult}");
#endif
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");
