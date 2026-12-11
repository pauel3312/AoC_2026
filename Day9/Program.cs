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

while (pending.Count > 0)
{
    var point = pending.Dequeue();
    queued.Remove(point);
    
    var location = points[point];
    if (!location.TryResolveLocal(points.GetValueOrDefault)) continue;
    
    foreach (var neighbour in location.Neighbours.Where(neighbour =>
                 IsPositionValid(neighbour) &&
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
        Console.Write(points[new Vec2I(j, i)].Value);
    Console.WriteLine();
}
#endif


watch.Restart();
var start = points.Values.First(v => v.Value != '#' && v.Value != '.');
var path = start.CurrentPath(p => points[p]);
var hashPath = path.ToHashSet();
path.EnsureCapacity(points.Count);
CompletePath();

var previous = path.Last();
var currentVector = path.Pop();
var lastVector = currentVector;
var nextVector = path.Pop();
while (path.Count > 0)
{
    points[currentVector].ChangeValue(previous, nextVector);
    previous = currentVector;
    currentVector = nextVector;
    nextVector = path.Pop();
}
points[nextVector].ChangeValue(currentVector, lastVector);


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

bool IsPositionValid(Vec2I pos) => pos.X < width && pos.Y < height && pos is { X: >= 0, Y: >= 0 };

int TilesMissing() => points.Count - (path.Count + blockageCount);

void CompletePath()
{
    var current = points[path.Pop()];
    var prev = points[path.Peek()];
    hashPath.Add(current.Position);
    path.Push(current.Position);
    Console.WriteLine(CompletePathRecursive(current, prev));
}

bool CompletePathRecursive(Location current, Location prev)
{
    if (current.Value == '#') return false;
    if (current.Value != '.')
    {
        var openLinks = current.OpenLinks();
        if (!openLinks.Remove(prev.Position)) return false;
        var next = points[openLinks.First()];
        if (!hashPath.Add(next.Position))
            return TilesMissing() == 0 && next.Position == path.Last();
        path.Push(next.Position);
        if (CompletePathRecursive(next, current))
            return true;
        Assert(path.Pop() == next.Position);
        hashPath.Remove(next.Position);
        return false;
    }
    
    var neighbours = current.OtherLinks(prev.Position).Where(IsPositionValid).ToList();
    var matching = neighbours
        .Where(n => !".#".Contains(points[n].Value)
                    && points[n].OpenLinks().Contains(current.Position))
        .ToList();
    if (matching.Count > 0)
        neighbours = matching;
    
    foreach (var neighbour in neighbours)
    {
        if (!points.TryGetValue(neighbour, out var next))
            continue;
        
        if (!hashPath.Add(neighbour))
        {
            if (TilesMissing() == 0 && neighbour == path.Last())
                return true;
            continue;
        }
        
        path.Push(neighbour);
        if (CompletePathRecursive(next, current))
            return true;
        Assert(path.Pop() == neighbour);
        hashPath.Remove(neighbour);
    }
    return false;
}