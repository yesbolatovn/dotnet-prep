namespace Dsa.Exercises;

// Replace `throw new NotImplementedException()` with your code, then: dotnet run -- arrays
public static class Arrays
{
    // LeetCode 41 (Hard): https://leetcode.com/problems/first-missing-positive/
    // missing-integer (you had this one): smallest positive integer NOT in a.
    // [1,3,6,4,1,2] -> 5,  [1,2,3] -> 4,  [-1,-3] -> 1.   Target: O(n)
    public static int MissingInteger(int[] a) => throw new NotImplementedException();

    // LeetCode 1 (Easy): https://leetcode.com/problems/two-sum/
    // two-sum: indices (ascending) of the two numbers that add up to target. Exactly one answer exists.
    // [2,7,11,15], 9 -> [0,1].   Target: O(n)
    public static int[] TwoSum(int[] nums, int target) => throw new NotImplementedException();

    // LeetCode 217 (Easy): https://leetcode.com/problems/contains-duplicate/
    // contains-duplicate: true if any value appears at least twice.   Target: O(n)
    public static bool ContainsDuplicate(int[] nums) => throw new NotImplementedException();

    // LeetCode 242 (Easy): https://leetcode.com/problems/valid-anagram/
    // valid-anagram: true if t uses exactly the same letters as s.   Target: O(n)
    public static bool IsAnagram(string s, string t) => throw new NotImplementedException();

    // LeetCode 387 (Easy): https://leetcode.com/problems/first-unique-character-in-a-string/
    // first-unique-char: index of the first character that appears once, or -1.
    // "leetcode" -> 0, "aabb" -> -1
    public static int FirstUniqueChar(string s) => throw new NotImplementedException();

    // LeetCode 49 (Medium): https://leetcode.com/problems/group-anagrams/
    // group-anagrams: group words that are anagrams of each other.
    // Keep input order: groups by first appearance, words in original order.
    public static List<List<string>> GroupAnagrams(string[] words) => throw new NotImplementedException();

    // LeetCode 347 (Medium): https://leetcode.com/problems/top-k-frequent-elements/
    // top-k-frequent: the k most frequent values, most frequent first (no ties in the tests).
    public static int[] TopKFrequent(int[] nums, int k) => throw new NotImplementedException();

    // LeetCode 238 (Medium): https://leetcode.com/problems/product-of-array-except-self/
    // product-except-self: result[i] = product of all elements except nums[i].
    // No division allowed.   Target: O(n)
    public static int[] ProductExceptSelf(int[] nums) => throw new NotImplementedException();

    // LeetCode 53 (Medium): https://leetcode.com/problems/maximum-subarray/
    // max-subarray: largest sum of a non-empty contiguous subarray.   Target: O(n)
    public static int MaxSubArray(int[] nums) => throw new NotImplementedException();

    // LeetCode 121 (Easy): https://leetcode.com/problems/best-time-to-buy-and-sell-stock/
    // best-time-stock: max profit from one buy followed by one sell; 0 if no profit is possible.
    public static int MaxProfit(int[] prices) => throw new NotImplementedException();

    // LeetCode 56 (Medium): https://leetcode.com/problems/merge-intervals/
    // merge-intervals: merge all overlapping intervals [start,end], sorted by start.
    // Touching intervals ([1,4],[4,5]) also merge.
    public static int[][] MergeIntervals(int[][] intervals) => throw new NotImplementedException();

    // LeetCode 128 (Medium): https://leetcode.com/problems/longest-consecutive-sequence/
    // longest-consecutive: length of the longest run of consecutive integers, any order.
    // [100,4,200,1,3,2] -> 4.   Target: O(n)
    public static int LongestConsecutive(int[] nums) => throw new NotImplementedException();
}
