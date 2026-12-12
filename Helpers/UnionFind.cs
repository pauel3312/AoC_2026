using System.Collections;

namespace Helpers;

/// <summary>
///     A disjoint set ("union-find") data structure.
///    Disjoint sets are stored in the form of a forest of trees. The root
///    of each tree is the "representative" of that set; two items with the
///    same representative are in the same set. This allows for efficient
///    `union` and `find` operations in nearly O(1) amortised time.
/// </summary>
/// <typeparam name="T">Type of the values</typeparam>
public class UnionFind<T>(): IReadOnlyCollection<T> where T : IEquatable<T>
{
    private Dictionary<T, T> _parent = new();
    private Dictionary<T, int> _size = new();
    
    public int[] SetSizes => [.. _size.Values];
    
    public UnionFind(IEnumerable<T> items) : this()
    {
        foreach (var item in items)
            Add(item);
    }
    
    
    public IEnumerator<T> GetEnumerator() => _parent.Keys.GetEnumerator();
    
    public void Add(T item)
    {
        if (Contains(item)) return;
        _parent[item] = item;
        _size[item] = 1;
    }
    
    public void Clear()
    {
        _parent = new Dictionary<T, T>();
        _size = new Dictionary<T, int>();
    }
    
    public bool Contains(T item) => _parent.ContainsKey(item);
    
    public int Count => _parent.Count;
    public bool IsReadOnly => false;
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    /// <summary>
    /// Find the "representative" (root of the corresponding tree) of
    /// the set containing the given item.
    ///     
    /// Path compression is used to flatten the structure of the tree,
    /// which makes future `find` operations faster.
    /// </summary>
    /// <param name="item">The item to find the representative for.</param>
    /// <returns>The representative of the set containing `item`.</returns>
    public T Find(T item)
    {
        if (!_parent.TryGetValue(item, out var parent))
            throw new KeyNotFoundException();
        if (!parent.Equals(item))
            _parent[item] = Find(parent);
        return _parent[item];
    }
    
    
    /// <summary>
    ///         Merge the sets containing the two given items into one set.
    /// </summary>
    /// <param name="item1">An item from the first set.</param>
    /// <param name="item2">An item from the second set.</param>
    public void Union(T item1, T item2)
    {
        Add(item1);
        Add(item2);
        var (root1, root2) = (Find(item1), Find(item2));
        if (root1.Equals(root2)) return;
        if (_size[root1] < _size[root2])
            (root1, root2) = (root2, root1);
        _parent[root2] = root1;
        _size[root1] += _size[root2];
        _size.Remove(root2);
    }
}