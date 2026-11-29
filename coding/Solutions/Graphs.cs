namespace Dsa.Solutions;

public static class Graphs
{
    public static int MaxDepth(TreeNode? root) =>
        root is null ? 0 : 1 + Math.Max(MaxDepth(root.Left), MaxDepth(root.Right));

    public static TreeNode? InvertTree(TreeNode? root)
    {
        if (root is null) return null;
        (root.Left, root.Right) = (InvertTree(root.Right), InvertTree(root.Left));
        return root;
    }

    // BFS: the queue size at the start of a round is the size of that level.
    public static List<List<int>> LevelOrder(TreeNode? root)
    {
        var result = new List<List<int>>();
        if (root is null) return result;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        while (queue.Count > 0)
        {
            var level = new List<int>();
            for (int i = queue.Count; i > 0; i--)
            {
                var node = queue.Dequeue();
                level.Add(node.Val);
                if (node.Left is not null) queue.Enqueue(node.Left);
                if (node.Right is not null) queue.Enqueue(node.Right);
            }
            result.Add(level);
        }
        return result;
    }

    // Pass down the allowed (min, max) range; comparing only with the parent is the classic mistake.
    public static bool IsValidBst(TreeNode? root)
    {
        static bool Check(TreeNode? n, long min, long max) =>
            n is null || (n.Val > min && n.Val < max && Check(n.Left, min, n.Val) && Check(n.Right, n.Val, max));
        return Check(root, long.MinValue, long.MaxValue);
    }

    // DFS flood fill from every unvisited land cell. O(rows * cols).
    public static int NumberOfIslands(string[] grid)
    {
        var cells = grid.Select(r => r.ToCharArray()).ToArray();
        void Sink(int r, int c)
        {
            if (r < 0 || r >= cells.Length || c < 0 || c >= cells[r].Length || cells[r][c] != '1') return;
            cells[r][c] = '0';
            Sink(r + 1, c); Sink(r - 1, c); Sink(r, c + 1); Sink(r, c - 1);
        }
        int count = 0;
        for (int r = 0; r < cells.Length; r++)
            for (int c = 0; c < cells[r].Length; c++)
                if (cells[r][c] == '1') { count++; Sink(r, c); }
        return count;
    }

    // Topological sort (Kahn): if every node can be removed, there is no cycle. O(V + E).
    public static bool CanFinish(int n, int[][] prerequisites)
    {
        var next = Enumerable.Range(0, n).Select(_ => new List<int>()).ToArray();
        var indegree = new int[n];
        foreach (var p in prerequisites) { next[p[1]].Add(p[0]); indegree[p[0]]++; }

        var ready = new Queue<int>(Enumerable.Range(0, n).Where(i => indegree[i] == 0));
        int done = 0;
        while (ready.Count > 0)
        {
            int course = ready.Dequeue();
            done++;
            foreach (int m in next[course])
                if (--indegree[m] == 0) ready.Enqueue(m);
        }
        return done == n;
    }

    // Backtracking: record the current set, then extend with later elements only.
    public static List<List<int>> Subsets(int[] nums)
    {
        var result = new List<List<int>>();
        var current = new List<int>();
        void Go(int start)
        {
            result.Add([.. current]);
            for (int i = start; i < nums.Length; i++)
            {
                current.Add(nums[i]);
                Go(i + 1);
                current.RemoveAt(current.Count - 1);
            }
        }
        Go(0);
        return result;
    }

    public static List<List<int>> Permutations(int[] nums)
    {
        var result = new List<List<int>>();
        var current = new List<int>();
        var used = new bool[nums.Length];
        void Go()
        {
            if (current.Count == nums.Length) { result.Add([.. current]); return; }
            for (int i = 0; i < nums.Length; i++)
            {
                if (used[i]) continue;
                used[i] = true; current.Add(nums[i]);
                Go();
                used[i] = false; current.RemoveAt(current.Count - 1);
            }
        }
        Go();
        return result;
    }

    // Fibonacci: ways(n) = ways(n-1) + ways(n-2). O(n) / O(1).
    public static int ClimbStairs(int n)
    {
        int a = 1, b = 1;
        for (int i = 2; i <= n; i++) (a, b) = (b, a + b);
        return b;
    }

    // At each house: skip it (keep best) or take it (best two back + value).
    public static int Rob(int[] nums)
    {
        int twoBack = 0, best = 0;
        foreach (int n in nums) (twoBack, best) = (best, Math.Max(best, twoBack + n));
        return best;
    }

    // dp[a] = fewest coins for amount a. O(amount * coins).
    public static int CoinChange(int[] coins, int amount)
    {
        var dp = new int[amount + 1];
        Array.Fill(dp, amount + 1);
        dp[0] = 0;
        for (int a = 1; a <= amount; a++)
            foreach (int c in coins)
                if (c <= a) dp[a] = Math.Min(dp[a], dp[a - c] + 1);
        return dp[amount] > amount ? -1 : dp[amount];
    }

    // tails[i] = smallest tail of an increasing subsequence of length i+1. O(n log n).
    public static int LengthOfLis(int[] nums)
    {
        var tails = new List<int>();
        foreach (int n in nums)
        {
            int i = tails.BinarySearch(n);
            if (i < 0) i = ~i;
            if (i == tails.Count) tails.Add(n); else tails[i] = n;
        }
        return tails.Count;
    }
}
