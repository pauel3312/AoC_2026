using System.Globalization;
using Helpers;
using static Helpers.Helpers;

namespace Day7;

public class Locations
{
    private bool _propagated;
    private static readonly string[] Keywords = ["is", "at", "from", "between", "and"];
    private readonly Dictionary<string, string[]> _references = new();
    private readonly Dictionary<string, string[]> _locations = new();
    private readonly Dictionary<string, Vec2I> _coordinates = new();
    private readonly Queue<string> _instructionsToResolve = new();
    private readonly HashSet<string> _resolvedInstructions = [];
    private readonly List<string> _allInstructions = [];
    
    public Vec2I ResolveLocation(string id)
    {
        PropagateCoordinates();
        return _coordinates.TryGetValue(id, out var coordinate)
            ? coordinate
            : LocationEquationSolver.Resolve(_allInstructions, id);
    }
    
    private void PropagateCoordinates()
    {
        if (_propagated) return;
        while (_instructionsToResolve.Count > 0)
        {
            var instr = _instructionsToResolve.Dequeue();
            var words = instr.Split();
            string? resolvedLocation = null;
            switch (words)
            {
                case [var id, "is", "at", var coordinatesText]:
                    _coordinates[id] = ParseVector(coordinatesText);
                    resolvedLocation = id;
                    break;
                case [var id, "is", "between", var arg1, "and", var arg2]:
                    _coordinates.TryGetValue(id, out var midpoint);
                    _coordinates.TryGetValue(arg1, out var p1);
                    _coordinates.TryGetValue(arg2, out var p2);
                    var nullCount = ((List<bool>)[midpoint is null, p1 is null, p2 is null]).Count(n => n);
                    if (nullCount == 1)
                    {
                        if (midpoint is null)
                        {
                            _coordinates[id] = (p1! + p2!) / 2;
                            resolvedLocation = id;
                        }
                        else if (p1 is null)
                        {
                            _coordinates[arg1] = midpoint + midpoint - p2!;
                            resolvedLocation = arg1;
                        }
                        else
                        {
                            _coordinates[arg2] = midpoint + midpoint - p1;
                            resolvedLocation = arg2;
                        }
                    }
                    else
                    {
                        Assert(nullCount == 2,
                            $"Tried to resolve a between instruction with no existing data!\n{instr}");
                        Assert(BetweenIsResolvableBySimilarity(instr, null, out var otherBetween));
                        var otherWords = otherBetween!.Split();
                        if (midpoint is not null)
                        {
                            _coordinates[otherWords[0]] = _coordinates[id];
                            resolvedLocation = otherWords[0];
                        }
                        else if (p1 is not null)
                        {
                            resolvedLocation = GetLocationReferences(otherWords) .First(w => w != id && w != arg2);
                            _coordinates[resolvedLocation] = _coordinates[arg1];
                        }
                        else if (p2 is not null)
                        {
                            resolvedLocation = GetLocationReferences(otherWords).First(w => w != id && w != arg1);
                            _coordinates[resolvedLocation] = _coordinates[arg2];
                        }
                        else throw new ApplicationException("Invalid state");
                    }
                    
                    break;
                case [var id, "is", var deltaStr, "from", var sourceLocation]:
                    var delta = ParseVector(deltaStr);
                    _coordinates.TryGetValue(id, out var target);
                    _coordinates.TryGetValue(sourceLocation, out var source);
                    if (source != null)
                    {
                        _coordinates[id] = source + delta;
                        resolvedLocation = id;
                    }
                    else
                    {
                        _coordinates[sourceLocation] = target! - delta;
                        resolvedLocation = sourceLocation;
                    }
                    
                    break;
                default:
                    throw new FormatException($"Invalid instruction: {instr}");
            }
            
            _resolvedInstructions.Add(instr);
            LocationResolved(resolvedLocation);
        }
        
        _propagated = true;
    }
    
    private void LocationResolved(string id)
    {
        string[] referencingInstructions = [];
        if (_locations.TryGetValue(id, out var location))
            referencingInstructions = location;
        if (_references.TryGetValue(id, out var references))
            referencingInstructions = [.. referencingInstructions, .. references];
        
        foreach (var instr in referencingInstructions.Where(w => IsResolvable(w))
                     .Where(w => !_resolvedInstructions.Contains(w)))
            _instructionsToResolve.Enqueue(instr);
    }
    
    internal static Vec2I ParseVector(string token)
    {
        var coordinates = token.Split(',');
        if (coordinates.Length != 2)
            throw new FormatException($"Invalid coordinate vector: {token}");
        
        return new Vec2I(
            int.Parse(coordinates[0], NumberStyles.Integer, CultureInfo.InvariantCulture),
            int.Parse(coordinates[1], NumberStyles.Integer, CultureInfo.InvariantCulture)
        );
    }
    
    private bool IsResolvable(string instr, HashSet<string>? forbiddenBetweens = null)
    {
        var words = instr.Split();
        switch (words[2])
        {
            case "at":
                return true;
            case "between":
                var count = GetLocationReferences(words).Count(word => _coordinates.ContainsKey(word));
                if (count > 1) return true;
                // return false;
                return BetweenIsResolvableBySimilarity(instr, forbiddenBetweens, out _);
            default:
                Assert(words[3] == "from", $"invalid instruction: {instr}");
                return _coordinates.ContainsKey(words[4]) || _coordinates.ContainsKey(words[0]);
        }
    }
    
    private bool BetweenIsResolvableBySimilarity(string instr, HashSet<string>? forbiddenBetweens,
        out string? similarBetween)
    {
        similarBetween = null;
        var words = instr.Split();
        Assert(words[2] == "between", $"Cannot resolve non-between instruction by similar between: {instr}");
        var locations = GetLocationReferences(words).ToList();
        var candidateInstructions = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var location in locations)
        {
            if (_locations.TryGetValue(location, out var instructions))
                foreach (var instruction in instructions)
                    candidateInstructions.Add(instruction);
            if (_references.TryGetValue(location, out instructions))
                foreach (var instruction in instructions)
                    candidateInstructions.Add(instruction);
        }
        
        var forbiddenBetweensLocal = forbiddenBetweens;
        candidateInstructions =
        [
            .. candidateInstructions
                .Where(w => !_resolvedInstructions.Contains(w))
                .Where(w => w != instr)
                .Where(w => !forbiddenBetweensLocal?.Contains(w) ?? true)
        ];
        while (candidateInstructions.Count != 0)
        {
            var candidate = candidateInstructions.First();
            var candidateWords = candidate.Split();
            if (candidateWords[2] != "between")
            {
                candidateInstructions.Remove(candidate);
                continue;
            }
            
            var candidateArguments = GetLocationReferences(candidateWords.Skip(1));
            if (candidateArguments.Any(otherId => !locations.Contains(otherId)))
            {
                if (candidateWords[0] != words[0])
                {
                    candidateInstructions.Remove(candidate);
                    continue;
                }
                
                string? targetArg = null;
                if (locations.Contains(candidateWords[3]))
                    targetArg = words[5];
                else if (locations.Contains(candidateWords[5]))
                    targetArg = words[3];
                if (targetArg == null)
                {
                    candidateInstructions.Remove(candidate);
                    continue;
                }
                
                if (forbiddenBetweens != null)
                    forbiddenBetweens.Add(candidate);
                else
                    forbiddenBetweens = [candidate];
                
                if (_coordinates.ContainsKey(targetArg))
                {
                    similarBetween = candidate;
                    return true;
                }
                
                forbiddenBetweens.Remove(candidate);
                candidateInstructions.Remove(candidate);
                continue;
            }
            
            // two arguments are the same between instr and candidate
            if (forbiddenBetweens != null)
                forbiddenBetweens.Add(candidate);
            else
                forbiddenBetweens = [candidate];
            
            if (_coordinates.ContainsKey(words[0]))
            {
                similarBetween = candidate;
                return true;
            }
            
            forbiddenBetweens.Remove(candidate);
            candidateInstructions.Remove(candidate);
        }
        
        return false;
    }
    
    
    private IEnumerable<string> GetLocationReferences(IEnumerable<string> words)
    {
        return words.Where(w => !Keywords.Contains(w) && !w.Contains(','));
    }
    
    public void AddInstruction(string instr)
    {
        _propagated = false;
        _allInstructions.Add(instr);
        var words = instr.Split();
        var id = words[0];
        if (!_locations.TryGetValue(id, out var location))
            _locations.Add(id, [instr]);
        else
            _locations[id] = [.. location, instr];
        
        foreach (var refId in GetLocationReferences(words.Skip(1)))
        {
            if (!_references.TryGetValue(refId, out var references))
                _references.Add(refId, [instr]);
            else
                _references[refId] = [.. references, instr];
        }
        
        if (IsResolvable(instr))
            _instructionsToResolve.Enqueue(instr);
    }
}