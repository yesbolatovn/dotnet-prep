using static Dsa.T;
using E = Dsa.Exercises;
using S = Dsa.Solutions;

namespace Dsa.Tests;

public static class AllTests
{
    static ListNode? L(params int[] v) => v.Reverse().Aggregate((ListNode?)null, (next, x) => new ListNode(x, next));
    static List<int> Vals(ListNode? n) { var r = new List<int>(); for (; n is not null; n = n.Next) r.Add(n.Val); return r; }
    static TreeNode N(int v, TreeNode? l = null, TreeNode? r = null) => new(v, l, r);
    static List<int> Li(params int[] v) => v.ToList();

    public static void Register()
    {
        // arrays
        Add("arrays", "missing-integer", E.Arrays.MissingInteger, S.Arrays.MissingInteger, f => {
            Eq(f([1,3,6,4,1,2]), 5); Eq(f([1,2,3]), 4); Eq(f([-1,-3]), 1); Eq(f([]), 1); Eq(f([2]), 1); });
        Add("arrays", "two-sum", E.Arrays.TwoSum, S.Arrays.TwoSum, f => {
            Eq(f([2,7,11,15], 9), [0,1]); Eq(f([3,2,4], 6), [1,2]); Eq(f([3,3], 6), [0,1]); });
        Add("arrays", "contains-duplicate", E.Arrays.ContainsDuplicate, S.Arrays.ContainsDuplicate, f => {
            Eq(f([1,2,3,1]), true); Eq(f([1,2,3]), false); Eq(f([]), false); });
        Add("arrays", "valid-anagram", E.Arrays.IsAnagram, S.Arrays.IsAnagram, f => {
            Eq(f("anagram","nagaram"), true); Eq(f("rat","car"), false); Eq(f("aab","abb"), false); Eq(f("a","ab"), false); });
        Add("arrays", "first-unique-char", E.Arrays.FirstUniqueChar, S.Arrays.FirstUniqueChar, f => {
            Eq(f("leetcode"), 0); Eq(f("loveleetcode"), 2); Eq(f("aabb"), -1); });
        Add("arrays", "group-anagrams", E.Arrays.GroupAnagrams, S.Arrays.GroupAnagrams, f =>
            Eq(f(["eat","tea","tan","ate","nat","bat"]), [["eat","tea","ate"],["tan","nat"],["bat"]]));
        Add("arrays", "top-k-frequent", E.Arrays.TopKFrequent, S.Arrays.TopKFrequent, f => {
            Eq(f([1,1,1,2,2,3], 2), [1,2]); Eq(f([4], 1), [4]); });
        Add("arrays", "product-except-self", E.Arrays.ProductExceptSelf, S.Arrays.ProductExceptSelf, f => {
            Eq(f([1,2,3,4]), [24,12,8,6]); Eq(f([-1,1,0,-3,3]), [0,0,9,0,0]); });
        Add("arrays", "max-subarray", E.Arrays.MaxSubArray, S.Arrays.MaxSubArray, f => {
            Eq(f([-2,1,-3,4,-1,2,1,-5,4]), 6); Eq(f([-3,-1,-2]), -1); Eq(f([5]), 5); });
        Add("arrays", "best-time-stock", E.Arrays.MaxProfit, S.Arrays.MaxProfit, f => {
            Eq(f([7,1,5,3,6,4]), 5); Eq(f([7,6,4,3,1]), 0); });
        Add("arrays", "merge-intervals", E.Arrays.MergeIntervals, S.Arrays.MergeIntervals, f => {
            Eq(f([[8,10],[1,3],[2,6],[15,18]]), [[1,6],[8,10],[15,18]]); Eq(f([[1,4],[4,5]]), [[1,5]]); Eq(f([[1,10],[2,3]]), [[1,10]]); });
        Add("arrays", "longest-consecutive", E.Arrays.LongestConsecutive, S.Arrays.LongestConsecutive, f => {
            Eq(f([100,4,200,1,3,2]), 4); Eq(f([0,3,7,2,5,8,4,6,0,1]), 9); Eq(f([]), 0); });

        // pointers / window / binary search
        Add("pointers", "valid-palindrome", E.Pointers.IsPalindrome, S.Pointers.IsPalindrome, f => {
            Eq(f("A man, a plan, a canal: Panama"), true); Eq(f("race a car"), false); Eq(f(" "), true); });
        Add("pointers", "move-zeroes", E.Pointers.MoveZeroes, S.Pointers.MoveZeroes, f => {
            int[] input = [0,1,0,3,12]; var output = f(input); Eq(output, [1,3,12,0,0]);
            Eq(ReferenceEquals(input, output), true, "must be in place:"); });
        Add("pointers", "three-sum", E.Pointers.ThreeSum, S.Pointers.ThreeSum, f => {
            Eq(f([-1,0,1,2,-1,-4]), [[-1,-1,2],[-1,0,1]]); Eq(f([0,0,0,0]), [[0,0,0]]); Eq(f([1,2]), []); });
        Add("pointers", "container-water", E.Pointers.MaxArea, S.Pointers.MaxArea, f => {
            Eq(f([1,8,6,2,5,4,8,3,7]), 49); Eq(f([1,1]), 1); });
        Add("pointers", "longest-substring", E.Pointers.LongestUniqueSubstring, S.Pointers.LongestUniqueSubstring, f => {
            Eq(f("abcabcbb"), 3); Eq(f("bbbbb"), 1); Eq(f("pwwkew"), 3); Eq(f("abba"), 2); Eq(f(""), 0); });
        Add("pointers", "binary-search", E.Pointers.BinarySearch, S.Pointers.BinarySearch, f => {
            Eq(f([-1,0,3,5,9,12], 9), 4); Eq(f([-1,0,3,5,9,12], 2), -1); Eq(f([], 1), -1); Eq(f([5], 5), 0); });
        Add("pointers", "search-rotated", E.Pointers.SearchRotated, S.Pointers.SearchRotated, f => {
            Eq(f([4,5,6,7,0,1,2], 0), 4); Eq(f([4,5,6,7,0,1,2], 3), -1); Eq(f([3,1], 1), 1); Eq(f([1], 0), -1); });

        // structures
        Add("structures", "valid-parentheses", E.Structures.ValidParentheses, S.Structures.ValidParentheses, f => {
            Eq(f("()[]{}"), true); Eq(f("([{}])"), true); Eq(f("(]"), false); Eq(f("("), false); Eq(f(")"), false); });
        Add("structures", "min-stack", E.Structures.CreateMinStack, S.Structures.CreateMinStack, f => {
            var s = f(); s.Push(-2); s.Push(0); s.Push(-3); Eq(s.GetMin(), -3); s.Pop(); Eq(s.Top(), 0); Eq(s.GetMin(), -2); });
        Add("structures", "daily-temperatures", E.Structures.DailyTemperatures, S.Structures.DailyTemperatures, f =>
            Eq(f([73,74,75,71,69,72,76,73]), [1,1,4,2,1,1,0,0]));
        Add("structures", "reverse-list", E.Structures.ReverseList, S.Structures.ReverseList, f => {
            Eq(Vals(f(L(1,2,3))), Li(3,2,1)); Eq(Vals(f(null)), Li()); });
        Add("structures", "merge-lists", E.Structures.MergeLists, S.Structures.MergeLists, f => {
            Eq(Vals(f(L(1,2,4), L(1,3,4))), Li(1,1,2,3,4,4)); Eq(Vals(f(null, L(0))), Li(0)); });
        Add("structures", "has-cycle", E.Structures.HasCycle, S.Structures.HasCycle, f => {
            var head = L(3,2,0,-4)!; Eq(f(head), false); head.Next!.Next!.Next!.Next = head.Next; Eq(f(head), true); Eq(f(null), false); });
        Add("structures", "kth-largest", E.Structures.KthLargest, S.Structures.KthLargest, f => {
            Eq(f([3,2,1,5,6,4], 2), 5); Eq(f([3,2,3,1,2,4,5,5,6], 4), 4); });
        Add("structures", "lru-cache", E.Structures.CreateLruCache, S.Structures.CreateLruCache, f => {
            var c = f(2); c.Put(1,1); c.Put(2,2); Eq(c.Get(1), 1); c.Put(3,3); Eq(c.Get(2), -1);
            c.Put(4,4); Eq(c.Get(1), -1); Eq(c.Get(3), 3); Eq(c.Get(4), 4);
            c.Put(3,30); c.Put(5,5); Eq(c.Get(3), 30); Eq(c.Get(4), -1); });

        // trees
        Add("trees", "max-depth", E.Graphs.MaxDepth, S.Graphs.MaxDepth, f => {
            Eq(f(N(3, N(9), N(20, N(15), N(7)))), 3); Eq(f(null), 0); });
        Add("trees", "invert-tree", E.Graphs.InvertTree, S.Graphs.InvertTree, f => {
            var r = f(N(2, N(1), N(3)))!; Eq(r.Left!.Val, 3); Eq(r.Right!.Val, 1); Eq(f(null) is null, true); });
        Add("trees", "level-order", E.Graphs.LevelOrder, S.Graphs.LevelOrder, f => {
            Eq(f(N(3, N(9), N(20, N(15), N(7)))), [[3],[9,20],[15,7]]); Eq(f(null), []); });
        Add("trees", "validate-bst", E.Graphs.IsValidBst, S.Graphs.IsValidBst, f => {
            Eq(f(N(2, N(1), N(3))), true); Eq(f(N(5, N(1), N(6, N(4), N(7)))), false); Eq(f(N(2, N(2))), false); Eq(f(N(int.MaxValue)), true); });

        // graphs
        Add("graphs", "number-of-islands", E.Graphs.NumberOfIslands, S.Graphs.NumberOfIslands, f => {
            Eq(f(["11000","11000","00100","00011"]), 3); Eq(f(["111","010","111"]), 1); Eq(f(["000"]), 0); });
        Add("graphs", "course-schedule", E.Graphs.CanFinish, S.Graphs.CanFinish, f => {
            Eq(f(2, [[1,0]]), true); Eq(f(2, [[1,0],[0,1]]), false); Eq(f(4, [[1,0],[2,0],[3,1],[3,2]]), true); });

        // recursion / backtracking
        Add("recursion", "subsets", E.Graphs.Subsets, S.Graphs.Subsets, f =>
            Eq(f([1,2,3]), [[],[1],[1,2],[1,2,3],[1,3],[2],[2,3],[3]]));
        Add("recursion", "permutations", E.Graphs.Permutations, S.Graphs.Permutations, f =>
            Eq(f([1,2,3]), [[1,2,3],[1,3,2],[2,1,3],[2,3,1],[3,1,2],[3,2,1]]));

        // dp
        Add("dp", "climbing-stairs", E.Graphs.ClimbStairs, S.Graphs.ClimbStairs, f => {
            Eq(f(1), 1); Eq(f(2), 2); Eq(f(3), 3); Eq(f(10), 89); });
        Add("dp", "house-robber", E.Graphs.Rob, S.Graphs.Rob, f => {
            Eq(f([1,2,3,1]), 4); Eq(f([2,7,9,3,1]), 12); Eq(f([2,1,1,2]), 4); Eq(f([]), 0); });
        Add("dp", "coin-change", E.Graphs.CoinChange, S.Graphs.CoinChange, f => {
            Eq(f([1,2,5], 11), 3); Eq(f([2], 3), -1); Eq(f([1], 0), 0); Eq(f([1,3,4], 6), 2); });
        Add("dp", "increasing-subsequence", E.Graphs.LengthOfLis, S.Graphs.LengthOfLis, f => {
            Eq(f([10,9,2,5,3,7,101,18]), 4); Eq(f([7,7,7]), 1); });

        // bug fixing
        Add("bugfix", "square-sticks", E.BugFix.SquareSticks, S.BugFix.SquareSticks, f => {
            Eq(f(10,21), 7); Eq(f(13,11), 5); Eq(f(2,1), 0); Eq(f(1,8), 2); Eq(f(1,100), 25); });
        Add("bugfix", "last-n", E.BugFix.LastN, S.BugFix.LastN, f => {
            Eq(f(Li(1,2,3,4), 2), Li(3,4)); Eq(f(Li(1), 5), Li(1)); });
        Add("bugfix", "average", E.BugFix.Average, S.BugFix.Average, f => Eq(f([1,2]), 1.5));
        Add("bugfix", "multipliers", E.BugFix.Multipliers, S.BugFix.Multipliers, f =>
            Eq(f(3).Select(m => m(10)).ToList(), Li(0,10,20)));
        Add("bugfix", "remove-evens", E.BugFix.RemoveEvens, S.BugFix.RemoveEvens, f =>
            Eq(f(Li(2,4,1,6,8,3)), Li(1,3)));
        Add("bugfix", "parallel-count", E.BugFix.CountEvens, S.BugFix.CountEvens, f => {
            var data = Enumerable.Range(0, 2_000_000).ToArray();
            for (int i = 0; i < 5; i++) Eq(f(data), 1_000_000); });
        Add("bugfix", "max-of", E.BugFix.MaxOf, S.BugFix.MaxOf, f => { Eq(f([1,5,2]), 5); Eq(f([-5,-2,-9]), -2); });
    }
}
