namespace Dsa.Solutions;

public static class BugFix
{
    // FIX: start at Max, not Min - all four sides can come from the longer stick (a=1, b=100 -> 25).
    public static int SquareSticks(int a, int b)
    {
        for (int side = Math.Max(a, b); side > 0; side--)
            if (a / side + b / side >= 4)
                return side;
        return 0;
    }

    // FIX: `< items.Count`, not `< items.Count - 1` (off by one).
    public static List<int> LastN(List<int> items, int n)
    {
        var result = new List<int>();
        for (int i = Math.Max(0, items.Count - n); i < items.Count; i++)
            result.Add(items[i]);
        return result;
    }

    // FIX: integer division truncates; cast to double before dividing.
    public static double Average(int[] values)
    {
        int sum = 0;
        foreach (var v in values) sum += v;
        return (double)sum / values.Length;
    }

    // FIX: lambdas capture the variable, not its value; copy it inside the loop.
    public static List<Func<int, int>> Multipliers(int count)
    {
        var result = new List<Func<int, int>>();
        int i = 0;
        for (; i < count; i++)
        { int copy = i; result.Add(x => x * copy); }
        return result;
    }

    // FIX: iterate backwards, otherwise removing shifts the next element and it is skipped.
    public static List<int> RemoveEvens(List<int> items)
    {
        for (int i = items.Count - 1; i >= 0; i--)
            if (items[i] % 2 == 0)
                items.RemoveAt(i);
        return items;
    }

    // FIX: count++ is not atomic; use Interlocked.
    public static int CountEvens(int[] values)
    {
        int count = 0;
        Parallel.ForEach(values, v => { if (v % 2 == 0) Interlocked.Increment(ref count); });
        return count;
    }

    // FIX: starting at 0 is wrong when every value is negative.
    public static int MaxOf(int[] values)
    {
        int max = int.MinValue;
        foreach (var v in values)
            if (v > max) max = v;
        return max;
    }
}
