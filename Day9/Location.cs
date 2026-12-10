using Helpers;

namespace Day9;

public class Location(Vec2I position, char value)
{
    public Vec2I Up => new Vec2I(0, -1) + Position;
    public Vec2I Left => new Vec2I(-1, 0) + Position;
    public Vec2I Down => new Vec2I(0, 1) + Position;
    public Vec2I Right => new Vec2I(1, 0) + Position;
    
    public List<Vec2I> Neighbours => [Up, Left, Down, Right];
    
    private int BasePrintTime => Value switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0
    };
    
    
    public Vec2I Position { get; } = position;
    public char Value { get; private set; } = value;
    
    public int PrintTime => BasePrintTime * (Position.Y + 1000 * Position.X + 1);
    
    public (LinkState Up, LinkState Left, LinkState Down, LinkState Right) LinkStates() => Value switch
    {
        '.' => (LinkState.Unknown, LinkState.Unknown, LinkState.Unknown, LinkState.Unknown),
        '#' => (LinkState.Blocked, LinkState.Blocked, LinkState.Blocked, LinkState.Blocked),
        '|' => (LinkState.Open, LinkState.Blocked, LinkState.Open, LinkState.Blocked),
        '-' => (LinkState.Blocked, LinkState.Open, LinkState.Blocked, LinkState.Open),
        '7' => (LinkState.Blocked, LinkState.Open, LinkState.Open, LinkState.Blocked),
        'F' => (LinkState.Blocked, LinkState.Blocked, LinkState.Open, LinkState.Open),
        'L' => (LinkState.Open, LinkState.Blocked, LinkState.Blocked, LinkState.Open),
        'J' => (LinkState.Open, LinkState.Open, LinkState.Blocked, LinkState.Blocked),
        _ => throw new Exception($"Invalid value: {Value}")
    };
    
    public bool TryResolveLocal(Func<Vec2I, Location?> getter)
    {
        if (Value != '.') return false;
        var links = new List<LinkState>
        {
            getter(Up)?.LinkStates().Down ?? LinkState.Blocked,
            getter(Left)?.LinkStates().Right ?? LinkState.Blocked,
            getter(Down)?.LinkStates().Up ?? LinkState.Blocked,
            getter(Right)?.LinkStates().Left ?? LinkState.Blocked
        };
        var nAvailableLinks = links.Count(linkState => linkState != LinkState.Blocked);
        var nForcedLinks = links.Count(linkState => linkState == LinkState.Open);
        int firstOpen;
        int secondOpen;
        if (nForcedLinks == 2)
        {
            firstOpen = links.IndexOf(LinkState.Open);
            secondOpen = links[(firstOpen + 1)..].IndexOf(LinkState.Open) + firstOpen + 1;
        }
        else if (nAvailableLinks == 2)
        {
            firstOpen = links.FindIndex(l => l != LinkState.Blocked);
            secondOpen = links.Skip(firstOpen + 1).ToList().FindIndex(l => l != LinkState.Blocked) + firstOpen + 1;
        }
        else return false;
        
        char? resolvedValue = (firstOpen, secondOpen) switch
        {
            (0, 1) => 'J',
            (0, 2) => '|',
            (0, 3) => 'L',
            (1, 2) => '7',
            (1, 3) => '-',
            (2, 3) => 'F',
            _ => null
        };
        
        if (resolvedValue is null) return false;
        Value = resolvedValue.Value;
        return true;
    }
}

public enum LinkState
{
    Open,
    Blocked,
    Unknown
}