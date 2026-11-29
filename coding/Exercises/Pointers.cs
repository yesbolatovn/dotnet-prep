namespace Dsa.Exercises;

// Two pointers, sliding window, binary search, stack.  dotnet run -- pointers
public static class Pointers
{
    // LeetCode 125 (Easy): https://leetcode.com/problems/valid-palindrome/
    // valid-palindrome: ignore non-alphanumerics and case.  "A man, a plan, a canal: Panama" -> true
    public static bool IsPalindrome(string s) => throw new NotImplementedException();

    // LeetCode 283 (Easy): https://leetcode.com/problems/move-zeroes/
    // move-zeroes: move all zeroes to the end IN PLACE, keeping the order of the others; return the same array.
    public static int[] MoveZeroes(int[] nums) => throw new NotImplementedException();

    // LeetCode 15 (Medium): https://leetcode.com/problems/3sum/
    // three-sum: all unique triplets summing to 0. Each triplet ascending, list in lexicographic order.
    public static List<int[]> ThreeSum(int[] nums) => throw new NotImplementedException();

    // LeetCode 11 (Medium): https://leetcode.com/problems/container-with-most-water/
    // container-water: pick two lines; area = distance * shorter height. Return the max.   Target: O(n)
    public static int MaxArea(int[] height) => throw new NotImplementedException();

    // LeetCode 3 (Medium): https://leetcode.com/problems/longest-substring-without-repeating-characters/
    // longest-substring: length of the longest substring without repeating characters.   Target: O(n)
    public static int LongestUniqueSubstring(string s) => throw new NotImplementedException();

    // LeetCode 704 (Easy): https://leetcode.com/problems/binary-search/
    // binary-search: index of target in a sorted array, or -1.   Target: O(log n)
    public static int BinarySearch(int[] nums, int target) => throw new NotImplementedException();

    // LeetCode 33 (Medium): https://leetcode.com/problems/search-in-rotated-sorted-array/
    // search-rotated: sorted array of distinct values was rotated, e.g. [4,5,6,7,0,1,2].
    // Return the index of target or -1.   Target: O(log n)
    public static int SearchRotated(int[] nums, int target) => throw new NotImplementedException();
}
