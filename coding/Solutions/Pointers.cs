namespace Dsa.Solutions;

public static class Pointers
{
    public static bool IsPalindrome(string s)
    {
        int l = 0, r = s.Length - 1;
        while (l < r)
        {
            if (!char.IsLetterOrDigit(s[l])) l++;
            else if (!char.IsLetterOrDigit(s[r])) r--;
            else if (char.ToLowerInvariant(s[l++]) != char.ToLowerInvariant(s[r--])) return false;
        }
        return true;
    }

    // `write` is where the next non-zero goes. O(n) / O(1).
    public static int[] MoveZeroes(int[] nums)
    {
        int write = 0;
        for (int read = 0; read < nums.Length; read++)
            if (nums[read] != 0)
            {
                (nums[write], nums[read]) = (nums[read], nums[write]);
                write++;
            }
        return nums;
    }

    // Sort, fix one value, two pointers for the rest, skip duplicates. O(n^2).
    public static List<int[]> ThreeSum(int[] nums)
    {
        var a = (int[])nums.Clone();
        Array.Sort(a);
        var result = new List<int[]>();
        for (int i = 0; i < a.Length - 2; i++)
        {
            if (i > 0 && a[i] == a[i - 1]) continue;
            int l = i + 1, r = a.Length - 1;
            while (l < r)
            {
                int sum = a[i] + a[l] + a[r];
                if (sum < 0) l++;
                else if (sum > 0) r--;
                else
                {
                    result.Add([a[i], a[l], a[r]]);
                    l++; r--;
                    while (l < r && a[l] == a[l - 1]) l++;
                }
            }
        }
        return result;
    }

    // Moving the taller side can never help, so move the shorter one. O(n).
    public static int MaxArea(int[] height)
    {
        int l = 0, r = height.Length - 1, best = 0;
        while (l < r)
        {
            best = Math.Max(best, (r - l) * Math.Min(height[l], height[r]));
            if (height[l] < height[r]) l++; else r--;
        }
        return best;
    }

    // Sliding window: jump the left edge past the previous occurrence. O(n).
    public static int LongestUniqueSubstring(string s)
    {
        var last = new Dictionary<char, int>();
        int start = 0, best = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (last.TryGetValue(s[i], out int p) && p >= start) start = p + 1;
            last[s[i]] = i;
            best = Math.Max(best, i - start + 1);
        }
        return best;
    }

    public static int BinarySearch(int[] nums, int target)
    {
        int l = 0, r = nums.Length - 1;
        while (l <= r)
        {
            int mid = l + (r - l) / 2;     // avoids overflow of (l + r)
            if (nums[mid] == target) return mid;
            if (nums[mid] < target) l = mid + 1; else r = mid - 1;
        }
        return -1;
    }

    // At every step one half is sorted; check whether the target lies inside it. O(log n).
    public static int SearchRotated(int[] nums, int target)
    {
        int l = 0, r = nums.Length - 1;
        while (l <= r)
        {
            int mid = l + (r - l) / 2;
            if (nums[mid] == target) return mid;
            if (nums[l] <= nums[mid])
            {
                if (nums[l] <= target && target < nums[mid]) r = mid - 1; else l = mid + 1;
            }
            else
            {
                if (nums[mid] < target && target <= nums[r]) l = mid + 1; else r = mid - 1;
            }
        }
        return -1;
    }
}
