using System.Diagnostics;
using Day5;

#if DEBUG
const string inputFileName = "test.txt";
#else
const string inputFileName = "data.txt";
#endif

IOperator Parse(string input)
{
    if (input[0] != '[' || input[^1] != ']') throw new ArgumentException("Invalid input format");
    switch (input[1])
    {
        case '*':
            return new Mul(uint.Parse(input[2..^1]));
        case '/':
            return new Div(uint.Parse(input[2..^1]));
        case 'o':
            return input.Contains("oct") ? new Oct() : throw new ArgumentException("Invalid input format");
        case 'b':
            return input.Contains("bksp") ? new Bksp() : throw new ArgumentException("Invalid input format");
        default:
            if (!input.Contains("->"))
            {
                var value = uint.Parse(input[1..^1]);
                return new Num(value);
            }
            var index = input.IndexOf("->", StringComparison.Ordinal);
            var inValue = uint.Parse(input[1..index]);
            var outValue = uint.Parse(input[(index + 2)..^1]);
            return new Repl(inValue, outValue);
    }
}

var watch = new Stopwatch();


var inputPath = Path.Combine(AppContext.BaseDirectory, "AoC_Sources", inputFileName);
var file = File.ReadAllText(inputPath);
watch.Start();
var allowedOperators = file.Split().Select(Parse).ToList();
watch.Stop();
Console.WriteLine($"Parsed file in {watch.ElapsedMilliseconds}ms");
watch.Reset();

var starterOperators = allowedOperators.Where(op => !op.ConservesZero).ToList();
var partOneReachedNumbers = new HashSet<uint>();
var partTwoReachedNumbers = new HashSet<uint>();

watch.Start();
foreach (var usedOperators in starterOperators.Select(op => new List<IOperator> { op }))
    PartOneRecursive(usedOperators);

var partOneResult = partOneReachedNumbers.Aggregate(0, (current, n) => (int)(current + n));
watch.Stop();
Console.WriteLine($"Part one in {watch.ElapsedMilliseconds}ms");
watch.Reset();

watch.Start();
foreach (var op in starterOperators)
    PartTwoRecursive(op.Execute(0));
var partTwoResult = partTwoReachedNumbers.Aggregate(0, (current, n) => (int)(current + n));
watch.Stop();
Console.WriteLine($"Part two in {watch.ElapsedMilliseconds}ms");

uint GetResult(List<IOperator> instructions)
{
    return instructions.Aggregate(0u, (current, op) => op.Execute(current));
}

void PartOneRecursive(List<IOperator> usedOperators)
{
    var reached = GetResult(usedOperators);
    partOneReachedNumbers.Add(reached);
    
    if (usedOperators.Count == 3) return;
    foreach (var op in allowedOperators)
        PartOneRecursive([.. usedOperators, op]);
}

void PartTwoRecursive(uint value)
{
    if (!partTwoReachedNumbers.Add(value)) return;
    foreach (var op in allowedOperators.Where(op => op.Eligible(value)))
        PartTwoRecursive(op.Execute(value));
}

#if DEBUG
Debug.Assert(partOneResult == 4268, $"Incorrect result {partOneResult}");
Debug.Assert(partTwoResult == 35332647, $"Incorrect result {partTwoResult}");
#endif
Console.WriteLine($"Part 1: {partOneResult}");
Console.WriteLine($"Part 2: {partTwoResult}");