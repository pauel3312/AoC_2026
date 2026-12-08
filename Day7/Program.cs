using System.Diagnostics;
using Day7;
using Helpers;
using static Helpers.Helpers;

#if DEBUG
const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var lines = File.ReadAllLines(inputPath);

var watch = Stopwatch.StartNew();
var loc = new Locations();
foreach (var line in lines)
    loc.AddInstruction(line);
var partOneResult = loc.ResolveLocation("SHOVEL"); ;

watch.Stop();
Console.WriteLine($"Part 1 done in {watch.ElapsedMilliseconds}ms");
watch.Restart();
var partTwoResult = loc.ResolveLocation("X");
watch.Stop();
Console.WriteLine($"Part 2 done in {watch.ElapsedMilliseconds}ms");

Debug.Assert(partOneResult == new Vec2I(10185,13797), $"Incorrect result {partOneResult}");
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");
