using System.Drawing;
using System.Numerics;
using System.Runtime.Intrinsics;
using Helpers;

#if DEBUG
using System.Diagnostics;


const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var lines = File.ReadAllLines(inputPath);

var width = lines[0].Length;
var height = lines.Length;

var partOneResult = 0;
var partTwoResult = 0;

void PartOne(string line, int x0, int y0)
{
    foreach (var (x1Offset, value1) in line.Skip(x0 + 1).Index())
    {
        var side = x1Offset + 1;
        var x1 = side + x0;
        if (value1 != '#') continue;
        if (y0 + side >= width) continue;
        var line2 = lines[y0 + side];
        partOneResult += line2[x0] == '#' && line2[x1] == '#' ? 1 : 0;
    }
}

void PartTwo(int x0, int y0)
{
    Vec2I current = new(x0, y0);
    var horizontal = new Vec2I(0, 0);
    for (horizontal.X = 0; horizontal.X < width - x0; ++horizontal.X)
    {
        for (horizontal.Y = 1; horizontal.Y < height - y0; ++horizontal.Y)
        {
            Vec2I vertical = new(-horizontal.Y, horizontal.X);
            Vec2I[] positions = [current + horizontal, current + vertical, current + horizontal + vertical];
            var valid = true;
            foreach (var total in positions)
            {
                if (total.X < 0 || total.Y < 0 || total.X >= width || total.Y >= height || lines[total.Y][total.X] != '#')
                {
                    valid = false;
                    break;
                }
            }
            partTwoResult += valid? 1 : 0;
        }
    }
}


foreach (var (y0, line) in lines.Index())
{
    foreach (var (x0, value) in line.Index())
    {
        if (value == '#')
        {
            PartOne(line, x0, y0);
            PartTwo(x0, y0);
        }
    }
}


#if DEBUG
Debug.Assert(partOneResult == 91, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 196, $"Incorrect result {partTwoResult}");
#endif
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");