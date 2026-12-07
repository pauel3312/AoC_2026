using System.Diagnostics;
using Helpers;
using static Helpers.Helpers;

namespace Day6.Graph;

public class UndirectedGraph
{
    private readonly Dictionary<int, Node> _nodes = [];
    
    public void AddNode(int id, int[] neighbours)
    {
        var create = !_nodes.TryGetValue(id, out var outNode);
        var node = outNode ?? new Node(id);
        foreach (var neighbourId in neighbours)
        {
            node.AddNeighbour(neighbourId);
            if (_nodes.TryGetValue(neighbourId, out var value))
                value.AddNeighbour(id);
            else
            {
                value = new Node(neighbourId);
                _nodes.Add(neighbourId, value);
                value.AddNeighbour(id);
            }
        }
        
        if (create)
            _nodes.Add(id, node);
    }
    
    public Node GetNode(int id)
    {
        return _nodes[id];
    }
    
    private Dictionary<int, int> BfsDistances(int startingId)
    {
        var bfsQueue = new Queue<int>();
        var distances = new Dictionary<int, int> { { startingId, 0 } };
        bfsQueue.Enqueue(startingId);
        
        while (bfsQueue.Count > 0)
        {
            var currentId = bfsQueue.Dequeue();
            foreach (var neigh in _nodes[currentId].Neighbours)
            {
                if (distances.TryAdd(neigh, distances[currentId] + 1))
                    bfsQueue.Enqueue(neigh);
            }
        }
        
        return distances;
    }
    
    private Node NextForward(Node current, Node previous)
    {
        if (!(current.Neighbours.Contains(previous.Id) && previous.Neighbours.Contains(current.Id)))
            throw new ArgumentException("Nodes are not neighbours");
        foreach (var node in current.Neighbours.Where(node => node != previous.Id).Select(n => _nodes[n]))
        {
            var isForward = node.Neighbours.Where(neigh => neigh != current.Id)
                .All(neigh => !previous.Neighbours.Contains(neigh));
            if (isForward)
                return node;
        }
        
        throw new ApplicationException("No next node found");
    }
    
    public void CreateCoordinates()
    {
        var node1 = _nodes[1];
        var node2 = _nodes[2];
        
        var distancesTo2 = BfsDistances(2);
        
        var coordinateDistance12 = node1.Coordinates! - node2.Coordinates!;
        var i = 0;
        Node coordinateOneNode;
        do
        {
            coordinateOneNode = _nodes[node1.Neighbours[i]];
            i++;
            // Ensure that the direction we are choosing is not going away from node 2.
        } while (distancesTo2[coordinateOneNode.Id] >= distancesTo2[node1.Id]);
        
        var currentNode = coordinateOneNode;
        
        var goBack = true;
        var prevNode = node1;
        var distanceToNode1 = 1;
        while (distancesTo2[currentNode.Id] < distancesTo2[prevNode.Id])
        {
            try
            {
                // While we are still approaching node 2.
                // If we are no longer approaching, it means either we reached node 2
                // or prevNode is on the same row or column as node 2.
                var nextNode = NextForward(currentNode, prevNode);
                prevNode = currentNode;
                currentNode = nextNode;
                distanceToNode1++;
            }
            catch (ApplicationException)
            {
                goBack = false;
                break;
            }
        }
        
        if (goBack)
            distanceToNode1--;
        
        
        bool otherAxisIsY;
        if (distanceToNode1 == Math.Abs(coordinateDistance12.X))
        {
            coordinateOneNode.Coordinates = new Vec2I(node1.Coordinates!.X + 1 * Math.Sign(-coordinateDistance12.X),
                node1.Coordinates!.Y);
            otherAxisIsY = true;
        }
        else if (distanceToNode1 == Math.Abs(coordinateDistance12.Y))
        {
            coordinateOneNode.Coordinates = new Vec2I(node1.Coordinates!.X,
                node1.Coordinates!.Y + 1 * Math.Sign(-coordinateDistance12.Y));
            otherAxisIsY = false;
        }
        else
        {
            throw new ApplicationException(
                "Invalid graph: reached a graph boundary but no coordinate corresponds to the number of steps taken from node 1.");
        }
        
        PopulateLineCoordinates(node1, coordinateOneNode);
        i = 0;
        // Get a node orthogonal to the line we just populated.
        Node coordinateTwoNode;
        do
        {
            coordinateTwoNode = _nodes[node1.Neighbours[i]];
            i++;
        } while (coordinateTwoNode.Coordinates != null);
        
        if (distancesTo2[1] > distancesTo2[coordinateTwoNode.Id])
        {
            coordinateTwoNode.Coordinates = otherAxisIsY
                ? new Vec2I(node1.Coordinates!.X, node1.Coordinates!.Y + 1 * Math.Sign(-coordinateDistance12.Y))
                : new Vec2I(node1.Coordinates!.X + 1 * Math.Sign(-coordinateDistance12.X), node1.Coordinates!.Y);
        }
        else
        {
            coordinateTwoNode.Coordinates = otherAxisIsY
                ? new Vec2I(node1.Coordinates!.X, node1.Coordinates!.Y + 1 * Math.Sign(coordinateDistance12.Y))
                : new Vec2I(node1.Coordinates!.X + 1 * Math.Sign(coordinateDistance12.X), node1.Coordinates!.Y);
        }
        
        PopulateLineCoordinates(node1, coordinateTwoNode); // NOT NEEDED but still nice
        
        i = 0;
        // Get a node orthogonal to the first populated line.
        var nodeOpposite = _nodes[
            coordinateOneNode.Neighbours
                .Where(n => coordinateTwoNode.Neighbours.Contains(n))
                .First(n => n != node1.Id)
        ];
        
        if (distancesTo2[coordinateOneNode.Id] > distancesTo2[nodeOpposite.Id])
        {
            nodeOpposite.Coordinates = otherAxisIsY
                ? new Vec2I(coordinateOneNode.Coordinates!.X,
                    coordinateOneNode.Coordinates!.Y + 1 * Math.Sign(-coordinateDistance12.Y))
                : new Vec2I(coordinateOneNode.Coordinates!.X + 1 * Math.Sign(-coordinateDistance12.X),
                    coordinateOneNode.Coordinates!.Y);
        }
        else
        {
            nodeOpposite.Coordinates = otherAxisIsY
                ? new Vec2I(coordinateOneNode.Coordinates!.X,
                    coordinateOneNode.Coordinates!.Y + 1 * Math.Sign(coordinateDistance12.Y))
                : new Vec2I(coordinateOneNode.Coordinates!.X + 1 * Math.Sign(coordinateDistance12.X),
                    coordinateOneNode.Coordinates!.Y);
        }
        
        PopulateLineCoordinates(coordinateTwoNode, nodeOpposite);
        PopulateLineCoordinates(coordinateOneNode, nodeOpposite);
        
        var currentOne = coordinateOneNode;
        var previousOne = node1;
        var currentTwo = nodeOpposite;
        var previousTwo = coordinateTwoNode;
        while (true)
        {
            try
            {
                var next = NextForward(currentOne, previousOne);
                previousOne = currentOne;
                currentOne = next;
                next = NextForward(currentTwo, previousTwo);
                previousTwo = currentTwo;
                currentTwo = next;
            }
            catch (ApplicationException)
            {
                break;
            }
            
            PopulateLineCoordinates(currentOne, currentTwo);
        }
        
        currentOne = node1;
        previousOne = coordinateOneNode;
        currentTwo = coordinateTwoNode;
        previousTwo = nodeOpposite;
        while (true)
        {
            try
            {
                var next = NextForward(currentOne, previousOne);
                previousOne = currentOne;
                currentOne = next;
                next = NextForward(currentTwo, previousTwo);
                previousTwo = currentTwo;
                currentTwo = next;
            }
            catch (ApplicationException)
            {
                break;
            }
            PopulateLineCoordinates(currentOne, currentTwo);
        }
    }
    
    private void PopulateLineCoordinates(Node first, Node second)
    {
        var current = second;
        var prev = first;
        if (first.Coordinates == null || second.Coordinates == null)
            throw new ApplicationException("Cannot populate line coordinates with nodes that don't have coordinates.");
        var coordinateDiff = current.Coordinates! - prev.Coordinates!;
        
        while (true)
        {
            try
            {
                var next = NextForward(current, prev);
                if (next.Coordinates == null)
                    next.Coordinates = current.Coordinates! + coordinateDiff;
                else
                    Assert(next.Coordinates.Equals(current.Coordinates! + coordinateDiff));
                prev = current;
                current = next;
            }
            catch (ApplicationException)
            {
                break;
            }
        }
        
        current = first;
        prev = second;
        coordinateDiff = current.Coordinates! - prev.Coordinates!;
        while (true)
        {
            try
            {
                var next = NextForward(current, prev);
                if (next.Coordinates == null)
                    next.Coordinates = current.Coordinates! + coordinateDiff;
                else
                    Assert(next.Coordinates.Equals(current.Coordinates! + coordinateDiff));
                prev = current;
                current = next;
            }
            catch (ApplicationException)
            {
                break;
            }
        }
    }
    
    
    public Node Center()
    {
        var corners = _nodes.Values.Where(node => node.Neighbours.Count == 2).ToList();
        Debug.Assert(corners.Count == 4, $"Invalid graph, got {corners.Count} corners (expected 4)");
        var distances = new Dictionary<int, int>();
        
        foreach (var localDistances in corners.Select(corner => BfsDistances(corner.Id)))
        {
            foreach (var (id, localDistance) in localDistances)
            {
                if (distances.TryGetValue(id, out var distance))
                    distances[id] = Math.Min(distance, localDistance);
                else
                    distances.Add(id, localDistance);
            }
        }
        
        return _nodes[distances.MaxBy(x => x.Value).Key];
    }
}