namespace Helpers;

public static class Helpers
{
    public static int Mod(int a, int n) {
        var r = a % n;
        return r < 0 ? r + n : r;
    }      
}