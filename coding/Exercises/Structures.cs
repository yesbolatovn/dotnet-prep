namespace Dsa.Exercises;

// Stacks, linked lists, heaps, design.  dotnet run -- structures
public static class Structures
{
    // LeetCode 20 (Easy): https://leetcode.com/problems/valid-parentheses/
    // valid-parentheses: are ()[]{} correctly matched and nested?
    public static bool ValidParentheses(string s) => throw new NotImplementedException();

    // LeetCode 155 (Medium): https://leetcode.com/problems/min-stack/
    // min-stack: a stack where GetMin is O(1). Implement the MinStack class at the bottom of this file.
    public static IMinStack CreateMinStack() => new MinStack();

    // LeetCode 739 (Medium): https://leetcode.com/problems/daily-temperatures/
    // daily-temperatures: for each day, how many days until a warmer one (0 if never).   Target: O(n)
    public static int[] DailyTemperatures(int[] t) => throw new NotImplementedException();

    // LeetCode 206 (Easy): https://leetcode.com/problems/reverse-linked-list/
    // reverse-list: reverse a singly linked list, return the new head.
    public static ListNode? ReverseList(ListNode? head) => throw new NotImplementedException();

    // LeetCode 21 (Easy): https://leetcode.com/problems/merge-two-sorted-lists/
    // merge-lists: merge two sorted linked lists.
    public static ListNode? MergeLists(ListNode? a, ListNode? b) => throw new NotImplementedException();

    // LeetCode 141 (Easy): https://leetcode.com/problems/linked-list-cycle/
    // has-cycle: does the list loop back on itself?   Target: O(1) extra space
    public static bool HasCycle(ListNode? head) => throw new NotImplementedException();

    // LeetCode 215 (Medium): https://leetcode.com/problems/kth-largest-element-in-an-array/
    // kth-largest: the k-th largest element (k starts at 1). Try PriorityQueue.
    public static int KthLargest(int[] nums, int k) => throw new NotImplementedException();

    // LeetCode 146 (Medium): https://leetcode.com/problems/lru-cache/
    // lru-cache: Get and Put in O(1); evict the least recently used. Implement LruCache below.
    public static ILruCache CreateLruCache(int capacity) => new LruCache(capacity);

    private class MinStack : IMinStack
    {
        public void Push(int value) => throw new NotImplementedException();
        public void Pop() => throw new NotImplementedException();
        public int Top() => throw new NotImplementedException();
        public int GetMin() => throw new NotImplementedException();
    }

    private class LruCache(int capacity) : ILruCache
    {
        private readonly int _capacity = capacity;
        public int Get(int key) => throw new NotImplementedException();
        public void Put(int key, int value) => throw new NotImplementedException();
    }
}
