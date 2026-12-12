using System.Diagnostics;
using System.Numerics;
using Day9;
using Helpers;
using static Helpers.Helpers;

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
var blockageCount = 0;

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
    
    if (character == '#') blockageCount++;
    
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
var connected = new Dictionary<Vec2I, HashSet<Vec2I>>();
var undecided = new Dictionary<Vec2I, HashSet<Vec2I>>();
var segments = new UnionFind<Vec2I>();
var repairPending = new Queue<Vec2I>();
var repairQueued = new HashSet<Vec2I>();

foreach (var location in points.Values.Where(location => location.Value != '#'))
{
    connected.Add(location.Position, []);
    undecided.Add(location.Position, location.Neighbours
        .Where(neighbour => points.TryGetValue(neighbour, out var other) && other.Value != '#')
        .ToHashSet());
    segments.Add(location.Position);
    repairPending.Enqueue(location.Position);
    repairQueued.Add(location.Position);
}
watch.Stop();
Console.WriteLine($"Setup done in {watch.ElapsedMilliseconds}ms");

watch.Restart();
foreach (var location in points.Values.Where(location => location.Value is not '.' and not '#'))
{
    var openLinks = location.OpenLinks().ToHashSet();
    DecideEdgesOf(location.Position, openLinks.Contains);
}

RepairSegmented();
var partOneResult = points.Values.Aggregate(BigInteger.Zero, (sum, p) => sum + p.PrintTime);
watch.Stop();
Console.WriteLine($"Part 1 done in {watch.ElapsedMilliseconds}ms");

#if DEBUG
for (var i = 0; i < height; i++)
{
    for (var j = 0; j < width!; j++)
        Console.Write(points[new Vec2I(j, i)].Value);
    Console.WriteLine();
}
#endif


watch.Restart();
while (PreventPrematureLoops())
    RepairSegmented();

var partTwoResult = points.Values.Aggregate(BigInteger.Zero, (sum, p) => sum + p.PrintTime);
watch.Stop();

Console.WriteLine($"Part 2 done in {watch.ElapsedMilliseconds}ms");

#if DEBUG
for (var i = 0; i < height; i++)
{
    for (var j = 0; j < width!; j++)
        Console.Write(points[new Vec2I(j, i)].Value);
    Console.WriteLine();
}
#endif

Debug.Assert(partOneResult == 1853455, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 2663193, $"Incorrect result {partTwoResult}");
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");
return;

void DecideEdge(Vec2I a, Vec2I b, bool connect)
{
    if (!undecided[a].Remove(b)) return;
    undecided[b].Remove(a);

    if (connect)
    {
        connected[a].Add(b);
        connected[b].Add(a);
        segments.Union(a, b);
    }

    foreach (var point in new[] { a, b })
    {
        if (repairQueued.Add(point)) repairPending.Enqueue(point);
        if (connected[point].Count != 2) continue;
        var edges = connected[point].ToArray();
        points[point].ChangeValue(edges[0], edges[1]);
    }
}

void DecideEdgesOf(Vec2I point, Func<Vec2I, bool> connectTo)
{
    foreach (var other in undecided[point].ToArray())
        DecideEdge(point, other, connectTo(other));
}

void RepairSegmented()
{
    while (repairPending.Count > 0)
    {
        var point = repairPending.Dequeue();
        repairQueued.Remove(point);

        var numEdges = connected[point].Count;
        var numUndecided = undecided[point].Count;

        if (numEdges == 2)
            DecideEdgesOf(point, _ => false);
        else if (numEdges + numUndecided == 2)
            DecideEdgesOf(point, _ => true);
    }
}

bool PreventPrematureLoops()
{
    if (segments.SetSizes.Length == 1) return false;

    var decidedAnyEdges = false;
    foreach (var point in connected.Keys.ToArray())
    {
        foreach (var other in undecided[point].ToArray())
        {
            if (!segments.Find(point).Equals(segments.Find(other))) continue;
            DecideEdge(point, other, false);
            decidedAnyEdges = true;
        }
    }
    return decidedAnyEdges;
}