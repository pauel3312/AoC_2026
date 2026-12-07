using System.Diagnostics;
using Day6.Graph;
using Helpers;

#if DEBUG
const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var lines = File.ReadAllLines(inputPath);

var graph = new UndirectedGraph();

foreach (var line in lines)
{
    var split1 = line.Split("-");
    var nodeId = int.Parse(split1[0]);
    var split2 = split1[1].Split(",");
    var neighbours = new int[split2.Length];
    foreach (var (i, neigh) in split2.Index())
        neighbours[i] = int.Parse(neigh);
    graph.AddNode(nodeId, neighbours);
}

var watch = new Stopwatch();

watch.Start();
var partOneResult = graph.Center().Id;
watch.Stop();
Console.WriteLine($"Part 1 done in {watch.ElapsedMilliseconds}ms");
watch.Reset();
watch.Start();
graph.CreateCoordinates();
#if DEBUG
var partTwoResult = graph.GetNode(7);
#else
var partTwoResult = graph.GetNode(2026);
#endif
watch.Stop();
Console.WriteLine($"Part 2 done in {watch.ElapsedMilliseconds}ms");


Debug.Assert(partOneResult == 6, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult.Coordinates! == new Vec2I(12, 22), $"Incorrect result {partTwoResult}");
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");