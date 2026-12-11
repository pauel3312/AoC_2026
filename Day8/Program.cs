using System.Diagnostics;
using static Helpers.Helpers;

#if DEBUG
const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var lines = File.ReadAllLines(inputPath);
Assert(lines.Length == 3);
var seed = lines[0].Split().Last();
var start = int.Parse(lines[1].Split().Last());
var len = int.Parse(lines[2].Split().Last());

var p2Start = start + 100000000000000;

static string Naive(string seed, int start, int len)
{
    var step = 1;
    var str = seed;
    while (str.Length < start + len)
    {
        str += new string(str[(step - 1)..(2 * step - 1)].Reverse().ToArray());
        step++;
    }
    return str[(start - 1)..(start+len-1)];
}
var watch = Stopwatch.StartNew();
var partOneResult = Naive(seed, start, len);
watch.Stop();
Console.WriteLine($"Part 1 done in {watch.ElapsedMilliseconds}ms");


long GetLenAfterStep(int step)
{
    var n = (long)step;
    return seed.Length + (n + 1) * n / 2;
}

int GetStepForIndex(long index)
{
    int n;
    for (n = 1; GetLenAfterStep(n) <= index; n++);
    return n;
}

char GetCharAtIndex(long index)
{
    if ((int)index < 1000)
        return Naive(seed, (int)index, 1)[0];
    var n = GetStepForIndex(index);
    
    // Length of the string needed for step n
    var prevLen = GetLenAfterStep(n-1);
    
    var prevIndex = 2*n - 1 - (index - prevLen);
    return GetCharAtIndex(prevIndex);
}

watch.Restart();
var partTwoResult = "";
for (var i = 0; i < len; i++)
    partTwoResult += GetCharAtIndex(p2Start + i-1);

watch.Stop();
Console.WriteLine($"Part 2 done in {watch.ElapsedMilliseconds}ms");

Debug.Assert(partOneResult == "dceacbed", $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == "edebcaac", $"Incorrect result {partTwoResult}");
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");