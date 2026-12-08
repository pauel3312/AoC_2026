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
    
    public Vec2I ResolveLocation(string id)
    {
        PropagateCoordinates();
        return _coordinates[id];
    }
    
    private void PropagateCoordinates()
    {
        if (_propagated) return;
        while (_instructionsToResolve.Count > 0)
        {
            var instr = _instructionsToResolve.Dequeue();
            var words = instr.Split();
            var id = words[0];
            string? resolvedLocation = null;
            switch (words[2])
            {
                case "at":
                    _coordinates[id] = ParseVector(words[3]);
                    resolvedLocation = id;
                    break;
                case "between":
                    _coordinates.TryGetValue(id, out var midpoint);
                    _coordinates.TryGetValue(words[3], out var p1);
                    _coordinates.TryGetValue(words[5], out var p2);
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
                            _coordinates[words[3]] = midpoint + midpoint - p2!;
                            resolvedLocation = words[3];
                        }
                        else
                        {
                            _coordinates[words[5]] = midpoint + midpoint - p1;
                            resolvedLocation = words[5];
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
                            resolvedLocation = GetLocationReferences(otherWords) .First(w => w != id && w != words[5]);
                            var otherLocation = words[3];
                            _coordinates[resolvedLocation] = _coordinates[otherLocation];
                        }
                        else if (p2 is not null)
                        {
                            resolvedLocation = GetLocationReferences(otherWords).First(w => w != id && w != words[3]);
                            var otherLocation = words[5];
                            _coordinates[resolvedLocation] = _coordinates[otherLocation];
                        }
                        else throw new ApplicationException("Invalid state");
                    }
                    
                    break;
                default:
                    Assert(words[3] == "from", $"invalid instruction: {instr}");
                    var delta = ParseVector(words[2]);
                    _coordinates.TryGetValue(id, out var target);
                    _coordinates.TryGetValue(words[4], out var source);
                    if (source != null)
                    {
                        _coordinates[id] = source + delta;
                        resolvedLocation = id;
                    }
                    else
                    {
                        _coordinates[words[4]] = target! - delta;
                        resolvedLocation = words[4];
                    }
                    
                    break;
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
    
    private Vec2I ParseVector(string token)
    {
        var coords = token.Split(',');
        return new Vec2I(int.Parse(coords[0]), int.Parse(coords[1]));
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