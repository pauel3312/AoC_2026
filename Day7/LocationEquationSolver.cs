// using System.Numerics;

using System.Numerics;
using Helpers;
using static Day7.Locations;

namespace Day7;

public static class LocationEquationSolver
{
    public static Vec2I Resolve(IEnumerable<string> instructions, string locationId)
    {
        var constraints = instructions.Select(ParseInstruction).ToArray();
        var instructionsByLocation = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        foreach (var (index, constraint) in constraints.Index())
        {
            foreach (var location in constraint.Locations)
            {
                if (!instructionsByLocation.TryGetValue(location, out var references))
                {
                    references = [];
                    instructionsByLocation.Add(location, references);
                }
                
                references.Add(index);
            }
        }
        
        if (!instructionsByLocation.ContainsKey(locationId))
            throw new InvalidOperationException($"No instructions define or reference location '{locationId}'.");
        
        var componentLocations = new HashSet<string>(StringComparer.Ordinal);
        var componentInstructionIndexes = new HashSet<int>();
        var locationsToVisit = new Queue<string>();
        locationsToVisit.Enqueue(locationId);
        while (locationsToVisit.Count > 0)
        {
            var location = locationsToVisit.Dequeue();
            if (!componentLocations.Add(location))
                continue;
            
            foreach (var connectedLocation in instructionsByLocation[location].Where(componentInstructionIndexes.Add)
                         .SelectMany(instructionIndex => constraints[instructionIndex].Locations))
                locationsToVisit.Enqueue(connectedLocation);
        }
        
        var component = componentInstructionIndexes
            .Order()
            .Select(index => constraints[index])
            .ToArray();
        var variables = component.SelectMany(constraint => constraint.Locations)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
        var variableIndexes = variables
            .Select((location, index) => (location, index))
            .ToDictionary(pair => pair.location, pair => pair.index, StringComparer.Ordinal);
        var targetIndex = variableIndexes[locationId];
        
        var x = SolveAxis(component, variableIndexes, variables.Length, targetIndex, true);
        var y = SolveAxis(component, variableIndexes, variables.Length, targetIndex, false);
        if (!x.IsInteger || !y.IsInteger)
            throw new InvalidOperationException($"Location '{locationId}' has a non-integer coordinate.");
        
        return new Vec2I(x.Numerator, y.Numerator);
    }
    
    private static LinearConstraint ParseInstruction(string instruction)
    {
        var words = instruction.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var coefficients = new Dictionary<string, int>(StringComparer.Ordinal);
        int x;
        int y;
        string[] locations;
        
        switch (words)
        {
            case [var location, "is", "at", var coordinatesText]:
            {
                var coordinates = ParseVector(coordinatesText);
                AddCoefficient(coefficients, location, 1);
                x = coordinates.X;
                y = coordinates.Y;
                locations = [location];
                break;
            }
            case [var destLocation, "is", var deltaStr, "from", var sourceLocation]:
            {
                var delta = ParseVector(deltaStr);
                AddCoefficient(coefficients, destLocation, 1);
                AddCoefficient(coefficients, sourceLocation, -1);
                x = delta.X;
                y = delta.Y;
                locations = new HashSet<string> { sourceLocation, destLocation }.ToArray();
                break;
            }
            case [var destLocation, "is", "between", var arg1, "and", var arg2]:
                AddCoefficient(coefficients, destLocation, 2);
                AddCoefficient(coefficients, arg1, -1);
                AddCoefficient(coefficients, arg2, -1);
                x = 0;
                y = 0;
                locations = new HashSet<string> { arg1, arg2, destLocation }.ToArray();
                break;
            default:
                throw new FormatException($"Invalid location instruction: {instruction}");
        }
        
        return new LinearConstraint(coefficients, x, y, locations);
    }
    
    private static void AddCoefficient(Dictionary<string, int> coefficients, string location,
        int value)
    {
        coefficients.TryGetValue(location, out var current);
        var combined = current + value;
        if (combined == 0)
            coefficients.Remove(location);
        else
            coefficients[location] = combined;
    }
    
    private static Rational SolveAxis(IReadOnlyList<LinearConstraint> constraints,
        Dictionary<string, int> variableIndexes, int variableCount, int targetIndex, bool xAxis)
    {
        var matrix = new Rational[constraints.Count][];
        foreach (var (rowIndex, constraint) in constraints.Index())
        {
            var row = new Rational[variableCount + 1];
            foreach (var (location, coefficient) in constraint.Coefficients)
                row[variableIndexes[location]] = new Rational(coefficient, 1);
            row[variableCount] = new Rational(xAxis ? constraint.X : constraint.Y, 1);
            matrix[rowIndex] = row;
        }
        
        var pivotRows = Enumerable.Repeat(-1, variableCount).ToArray();
        var nextPivotRow = 0;
        for (var column = 0; column < variableCount && nextPivotRow < matrix.Length; column++)
        {
            var pivotRow = nextPivotRow;
            while (pivotRow < matrix.Length && matrix[pivotRow][column].IsZero)
                pivotRow++;
            if (pivotRow == matrix.Length)
                continue;
            
            (matrix[nextPivotRow], matrix[pivotRow]) = (matrix[pivotRow], matrix[nextPivotRow]);
            var pivot = matrix[nextPivotRow][column];
            for (var currentColumn = 0; currentColumn <= variableCount; currentColumn++)
                matrix[nextPivotRow][currentColumn] /= pivot;
            
            foreach (var (rowIndex, row) in matrix.Index())
            {
                if (rowIndex == nextPivotRow)
                    continue;
                
                var factor = row[column];
                if (factor.IsZero)
                    continue;
                
                for (var currentColumn = 0; currentColumn <= variableCount; currentColumn++)
                    row[currentColumn] -= factor * matrix[nextPivotRow][currentColumn];
            }
            
            pivotRows[column] = nextPivotRow;
            nextPivotRow++;
        }
        
        if (matrix.Any(row => row.Take(variableCount).All(value => value.IsZero) && !row[variableCount].IsZero))
            throw new InvalidOperationException("The location instructions contain contradictory constraints.");
        
        var targetRow = pivotRows[targetIndex];
        if (targetRow < 0 || Enumerable.Range(0, variableCount)
                .Where(column => pivotRows[column] < 0)
                .Any(column => !matrix[targetRow][column].IsZero))
            throw new InvalidOperationException("The requested location is underdetermined by its constraints.");
        
        return matrix[targetRow][variableCount];
    }
    
    private sealed class LinearConstraint(
        Dictionary<string, int> coefficients,
        int x,
        int y,
        string[] locations)
    {
        public Dictionary<string, int> Coefficients { get; } = coefficients;
        public int X { get; } = x;
        public int Y { get; } = y;
        public string[] Locations { get; } = locations;
    }
    
    private static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
    
    private readonly struct Rational
    {
        public int Numerator { get; }
        public int Denominator => field == 0 ? 1 : field;
        public bool IsZero => Numerator == 0;
        public bool IsInteger => Denominator == 1;
        
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException();
            if (Math.Sign(denominator) < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
            
            var divisor = Gcd(int.Abs(numerator), denominator);
            Numerator = numerator / divisor;
            Denominator = denominator / divisor;
        }
        
        public static Rational operator +(Rational left, Rational right) =>
            new(left.Numerator * right.Denominator + right.Numerator * left.Denominator,
                left.Denominator * right.Denominator);
        
        public static Rational operator -(Rational left, Rational right) =>
            new(left.Numerator * right.Denominator - right.Numerator * left.Denominator,
                left.Denominator * right.Denominator);
        
        public static Rational operator *(Rational left, Rational right) =>
            new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);
        
        public static Rational operator /(Rational left, Rational right) =>
            new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
    }
}