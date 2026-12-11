namespace Helpers;

public class Vec2I(int x, int y) : IEquatable<Vec2I>
{
    public int X { get;} = x;
    public int Y { get;} = y;
    
    public static Vec2I operator +(Vec2I left, Vec2I right)
    {
        return new Vec2I(left.X + right.X, left.Y + right.Y);
    }
    
    public static Vec2I operator -(Vec2I self)
    {
        return new Vec2I(-self.X, -self.Y);
    }
    
    public static Vec2I operator -(Vec2I left, Vec2I right)
    {
        return new Vec2I(left.X - right.X, left.Y - right.Y);
    }
    
    public static bool operator ==(Vec2I? left, Vec2I? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return Equals(left, right);
    }
    
    public static bool operator !=(Vec2I? left, Vec2I? right)
    {
        if (left is null && right is null) return false;
        if (left is null || right is null) return true;
        return !(left == right);
    }
    
    public static Vec2I operator /(Vec2I left, int right)
    {
        return new Vec2I(left.X / right, left.Y / right);
    }
    
    public override string ToString() => $"Vec2I({X},{Y})";
    
    public bool Equals(Vec2I? other) => other != null && X == other.X && Y == other.Y;
    
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((Vec2I)obj);
    }
    
    // ReSharper disable NonReadonlyMemberInGetHashCode
    public override int GetHashCode() => HashCode.Combine(X, Y);
    // ReSharper restore NonReadonlyMemberInGetHashCode
    
    public Vec2I Abs()
    {
        return new Vec2I(Math.Abs(X), Math.Abs(Y));
    }
}