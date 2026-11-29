namespace Dsa.Exercises;

// Trees, graphs, recursion, dynamic programming.  dotnet run -- trees | graphs | recursion | dp
public static class Graphs
{
    // LeetCode 104 (Easy): https://leetcode.com/problems/maximum-depth-of-binary-tree/
    // max-depth: number of nodes on the longest root-to-leaf path.
    public static int MaxDepth(TreeNode? root) => throw new NotImplementedException();

    // LeetCode 226 (Easy): https://leetcode.com/problems/invert-binary-tree/
    // invert-tree: mirror the tree, return the root.
    public static TreeNode? InvertTree(TreeNode? root) => throw new NotImplementedException();

    // LeetCode 102 (Medium): https://leetcode.com/problems/binary-tree-level-order-traversal/
    // level-order: values level by level, left to right (BFS).
    public static List<List<int>> LevelOrder(TreeNode? root) => throw new NotImplementedException();

    // LeetCode 98 (Medium): https://leetcode.com/problems/validate-binary-search-tree/
    // validate-bst: is it a valid binary search tree (strictly smaller left, strictly larger right)?
    public static bool IsValidBst(TreeNode? root) => throw new NotImplementedException();

    // LeetCode 200 (Medium): https://leetcode.com/problems/number-of-islands/
    // number-of-islands: grid of '1' (land) and '0' (water); count islands joined up/down/left/right.
    public static int NumberOfIslands(string[] grid) => throw new NotImplementedException();

    // LeetCode 207 (Medium): https://leetcode.com/problems/course-schedule/
    // course-schedule: pair [a,b] means "take b before a". Can all n courses be finished? (cycle detection)
    public static bool CanFinish(int n, int[][] prerequisites) => throw new NotImplementedException();

    // LeetCode 78 (Medium): https://leetcode.com/problems/subsets/
    // subsets: all subsets of distinct numbers. Order: [], [1], [1,2], [1,2,3], [1,3], [2], [2,3], [3]
    public static List<List<int>> Subsets(int[] nums) => throw new NotImplementedException();

    // LeetCode 46 (Medium): https://leetcode.com/problems/permutations/
    // permutations: all orderings of distinct numbers, in the order produced by
    // trying elements left to right: [1,2,3], [1,3,2], [2,1,3], ...
    public static List<List<int>> Permutations(int[] nums) => throw new NotImplementedException();

    // LeetCode 70 (Easy): https://leetcode.com/problems/climbing-stairs/
    // climbing-stairs: you climb 1 or 2 steps at a time; how many ways to reach step n?
    public static int ClimbStairs(int n) => throw new NotImplementedException();

    // LeetCode 198 (Medium): https://leetcode.com/problems/house-robber/
    // house-robber: max sum of values where no two are adjacent.
    public static int Rob(int[] nums) => throw new NotImplementedException();

    // LeetCode 322 (Medium): https://leetcode.com/problems/coin-change/
    // coin-change: fewest coins making `amount` (unlimited supply), or -1.
    public static int CoinChange(int[] coins, int amount) => throw new NotImplementedException();

    // LeetCode 300 (Medium): https://leetcode.com/problems/longest-increasing-subsequence/
    // increasing-subsequence: length of the longest strictly increasing subsequence.
    public static int LengthOfLis(int[] nums) => throw new NotImplementedException();
}
