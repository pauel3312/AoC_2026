namespace Helpers;

public static class Helpers
{
    public static void Assert(bool predicate, string? message = null)
    {
        if (!predicate)
            throw new Exception(message ?? "Assertion failed");
    }
    
    public static int Mod(int a, int n) {
        var r = a % n;
        return r < 0 ? r + n : r;
    }      
}