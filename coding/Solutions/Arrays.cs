namespace Dsa.Solutions;

public static class Arrays
{
    // Hash set, then count up from 1. O(n) time, O(n) space.
    public static int MissingInteger(int[] a)
    {
        var seen = new HashSet<int>(a);
        int i = 1;
        while (seen.Contains(i)) i++;
        return i;
    }

    // Remember value -> index; look for the complement before adding. O(n) / O(n).
    public static int[] TwoSum(int[] nums, int target)
    {
        var index = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            if (index.TryGetValue(target - nums[i], out int j)) return [j, i];
            index[nums[i]] = i;
        }
        return [];
    }

    // HashSet.Add returns false for a duplicate. O(n) / O(n).
    public static bool ContainsDuplicate(int[] nums)
    {
        var seen = new HashSet<int>();
        return nums.Any(n => !seen.Add(n));
    }

    // Count up with s, count down with t. O(n).
    public static bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length) return false;
        var count = new Dictionary<char, int>();
        foreach (char c in s) count[c] = count.GetValueOrDefault(c) + 1;
        foreach (char c in t)
        {
            if (count.GetValueOrDefault(c) == 0) return false;
            count[c]--;
        }
        return true;
    }

    // Two passes: count, then find the first with count 1. O(n).
    public static int FirstUniqueChar(string s)
    {
        var count = new Dictionary<char, int>();
        foreach (char c in s) count[c] = count.GetValueOrDefault(c) + 1;
        for (int i = 0; i < s.Length; i++)
            if (count[s[i]] == 1) return i;
        return -1;
    }

    // Sorted letters are the group key. O(n * k log k). GroupBy preserves first-appearance order.
    public static List<List<string>> GroupAnagrams(string[] words) =>
        words.GroupBy(w => new string(w.Order().ToArray()))
             .Select(g => g.ToList())
             .ToList();

    // Count, then sort by count. O(n log n). Follow-up: bucket sort or a size-k heap.
    public static int[] TopKFrequent(int[] nums, int k) =>
        nums.GroupBy(n => n)
            .OrderByDescending(g => g.Count())
            .Take(k)
            .Select(g => g.Key)
            .ToArray();

    // Prefix product from the left, then suffix product from the right. O(n), O(1) extra.
    public static int[] ProductExceptSelf(int[] nums)
    {
        var result = new int[nums.Length];
        for (int i = 0, prefix = 1; i < nums.Length; i++) { result[i] = prefix; prefix *= nums[i]; }
        for (int i = nums.Length - 1, suffix = 1; i >= 0; i--) { result[i] *= suffix; suffix *= nums[i]; }
        return result;
    }

    // Kadane: either extend the current run or start again here. O(n) / O(1).
    public static int MaxSubArray(int[] nums)
    {
        int current = nums[0], best = nums[0];
        for (int i = 1; i < nums.Length; i++)
        {
            current = Math.Max(nums[i], current + nums[i]);
            best = Math.Max(best, current);
        }
        return best;
    }

    // Track the cheapest price so far. O(n) / O(1).
    public static int MaxProfit(int[] prices)
    {
        int min = int.MaxValue, best = 0;
        foreach (int p in prices)
        {
            min = Math.Min(min, p);
            best = Math.Max(best, p - min);
        }
        return best;
    }

    // Sort by start, extend the last merged interval while they overlap. O(n log n).
    public static int[][] MergeIntervals(int[][] intervals)
    {
        var result = new List<int[]>();
        foreach (var cur in intervals.OrderBy(i => i[0]))
        {
            if (result.Count > 0 && cur[0] <= result[^1][1])
                result[^1][1] = Math.Max(result[^1][1], cur[1]);
            else
                result.Add([cur[0], cur[1]]);
        }
        return result.ToArray();
    }

    // Only start counting at the beginning of a run (n-1 absent), so each value is visited once. O(n).
    public static int LongestConsecutive(int[] nums)
    {
        var set = new HashSet<int>(nums);
        int best = 0;
        foreach (int n in set)
        {
            if (set.Contains(n - 1)) continue;
            int length = 1;
            while (set.Contains(n + length)) length++;
            best = Math.Max(best, length);
        }
        return best;
    }
}
