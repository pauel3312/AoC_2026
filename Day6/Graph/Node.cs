using Helpers;

namespace Day6.Graph;

public class Node
{
    public Node(int id)
    {
        Id = id;
#if DEBUG
        Coordinates = id switch
        {
            1 => new Vec2I(11, 20),
            2 => new Vec2I(10, 22),
            3 => new Vec2I(12, 20),
            _ => null
        };
#else
        Coordinates = id switch
        {
            1 => new Vec2I(47, 30),
            2 => new Vec2I(29, 59),
            3 => new Vec2I(56, 35),
            _ => null
        };
#endif
    }
    
    private readonly List<int> _neighbourIDs = [];
    
    public IReadOnlyList<int> Neighbours => _neighbourIDs.AsReadOnly();
    
    public void AddNeighbour(int id) => _neighbourIDs.Add(id);
    
    public Vec2I? Coordinates;
    
    public int Id { get; }
    
    public override string ToString()
    {
        return $"Node({Id}: {Coordinates?.ToString() ?? "with nbs: " + string.Join(", ", _neighbourIDs)})";
    }
}