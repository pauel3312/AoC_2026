using System.Diagnostics;
using System.Numerics;
using Day9;
using Helpers;

#if DEBUG
const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var file = File.ReadAllText(inputPath);
var points = new Dictionary<Vec2I, Location>();

var x = 0;
var y = 0;
int? width = null;

var watch = Stopwatch.StartNew();
foreach (var character in file)
{
    if (character == '\n')
    {
        width ??= x;
        x = 0;
        y++;
        continue;
    }
    
    var position = new Vec2I(x, y);
    points.Add(position, new Location(position, character));
    x++;
}

var height = y + 1;

var pending = new Queue<Vec2I>();
var queued = new HashSet<Vec2I>();

foreach (var location in points.Values.Where(location => location.Value == '.' && queued.Add(location.Position)))
{
    pending.Enqueue(location.Position);
}

watch.Stop();
Console.WriteLine($"Parsing done in {watch.ElapsedMilliseconds}ms");

watch.Restart();

while (pending.Count > 0)
{
    var point = pending.Dequeue();
    queued.Remove(point);
    
    var location = points[point];
    if (!location.TryResolveLocal(points.GetValueOrDefault)) continue;
    
    foreach (var neighbour in location.Neighbours.Where(neighbour =>
                 neighbour.X < width && neighbour.Y < height && neighbour is { X: >= 0, Y: >= 0 } &&
                 queued.Add(neighbour)))
        pending.Enqueue(neighbour);
}

var partOneResult = points.Values.Aggregate(BigInteger.Zero, (sum, p) => sum + p.PrintTime);
watch.Stop();
Console.WriteLine($"Part 1 done in {watch.ElapsedMilliseconds}ms");

#if DEBUG
for (var i = 0; i < height; i++)
{
    for (var j = 0; j < width!; j++)
    {
        Console.Write(points[new Vec2I(j, i)].Value);
    }
    Console.WriteLine();
}
#endif

var partTwoResult = 0;

Debug.Assert(partOneResult == 1853455, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 0, $"Incorrect result {partTwoResult}");
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");