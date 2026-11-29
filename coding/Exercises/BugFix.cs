namespace Dsa.Exercises;

// "Find and fix the bug, changing AT MOST ONE LINE."  dotnet run -- bugfix
// Each method below compiles but is wrong. Do not rewrite it.
public static class BugFix
{
    // square-sticks (your Task 1): two sticks of length a and b. Cut 4 equal pieces (integer length)
    // to form a square. Return the largest possible side, or 0.
    public static int SquareSticks(int a, int b)
    {
        for (int side = Math.Min(a, b); side > 0; side--)
            if (a / side + b / side >= 4)
                return side;
        return 0;
    }

    // last-n: return the last n items (all of them if n is larger than the list).
    public static List<int> LastN(List<int> items, int n)
    {
        var result = new List<int>();
        for (int i = Math.Max(0, items.Count - n); i < items.Count - 1; i++)
            result.Add(items[i]);
        return result;
    }

    // average: average of the values, e.g. [1,2] -> 1.5
    public static double Average(int[] values)
    {
        int sum = 0;
        foreach (var v in values) sum += v;
        return sum / values.Length;
    }

    // multipliers: the i-th function must return x * i.
    public static List<Func<int, int>> Multipliers(int count)
    {
        var result = new List<Func<int, int>>();
        int i = 0;
        for (; i < count; i++)
            result.Add(x => x * i);
        return result;
    }

    // remove-evens: remove all even numbers from the list and return it.
    public static List<int> RemoveEvens(List<int> items)
    {
        for (int i = 0; i < items.Count; i++)
            if (items[i] % 2 == 0)
                items.RemoveAt(i);
        return items;
    }

    // parallel-count: count the even numbers using several threads.
    public static int CountEvens(int[] values)
    {
        int count = 0;
        Parallel.ForEach(values, v => { if (v % 2 == 0) count++; });
        return count;
    }

    // max-of: largest value of a non-empty array (values may be negative).
    public static int MaxOf(int[] values)
    {
        int max = 0;
        foreach (var v in values)
            if (v > max) max = v;
        return max;
    }
}
