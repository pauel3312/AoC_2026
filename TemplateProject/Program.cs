using System.Diagnostics;
using static Helpers.Helpers;

#if DEBUG
const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var lines = File.ReadAllLines(inputPath);
var file = File.ReadAllText(inputPath);



var partOneResult = 0;
var partTwoResult = 0;

Debug.Assert(partOneResult == 0, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 0, $"Incorrect result {partTwoResult}");
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");