namespace Dsa.Solutions;

public static class Structures
{
    // Push the expected closer; every closer must equal the top. O(n).
    public static bool ValidParentheses(string s)
    {
        var stack = new Stack<char>();
        foreach (char c in s)
        {
            if (c == '(') stack.Push(')');
            else if (c == '[') stack.Push(']');
            else if (c == '{') stack.Push('}');
            else if (stack.Count == 0 || stack.Pop() != c) return false;
        }
        return stack.Count == 0;
    }

    public static IMinStack CreateMinStack() => new MinStack();

    // Monotonic stack of indices still waiting for a warmer day. O(n).
    public static int[] DailyTemperatures(int[] t)
    {
        var result = new int[t.Length];
        var waiting = new Stack<int>();
        for (int i = 0; i < t.Length; i++)
        {
            while (waiting.Count > 0 && t[waiting.Peek()] < t[i])
            {
                int j = waiting.Pop();
                result[j] = i - j;
            }
            waiting.Push(i);
        }
        return result;
    }

    // Re-point each node to the previous one. O(n) / O(1).
    public static ListNode? ReverseList(ListNode? head)
    {
        ListNode? prev = null;
        while (head is not null) (head.Next, prev, head) = (prev, head, head.Next);
        return prev;
    }

    // A dummy head removes the special case for the first node. O(n + m).
    public static ListNode? MergeLists(ListNode? a, ListNode? b)
    {
        var dummy = new ListNode(0);
        var tail = dummy;
        while (a is not null && b is not null)
        {
            if (a.Val <= b.Val) { tail.Next = a; a = a.Next; }
            else { tail.Next = b; b = b.Next; }
            tail = tail.Next;
        }
        tail.Next = a ?? b;
        return dummy.Next;
    }

    // Floyd: slow moves 1, fast moves 2; they meet only if there is a cycle. O(n) / O(1).
    public static bool HasCycle(ListNode? head)
    {
        var slow = head;
        var fast = head;
        while (fast?.Next is not null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;
            if (ReferenceEquals(slow, fast)) return true;
        }
        return false;
    }

    // Min-heap holding the k largest seen; its top is the answer. O(n log k).
    public static int KthLargest(int[] nums, int k)
    {
        var heap = new PriorityQueue<int, int>();
        foreach (int n in nums)
        {
            heap.Enqueue(n, n);
            if (heap.Count > k) heap.Dequeue();
        }
        return heap.Peek();
    }

    public static ILruCache CreateLruCache(int capacity) => new LruCache(capacity);

    // Each entry stores the minimum at the time it was pushed.
    private class MinStack : IMinStack
    {
        private readonly Stack<(int Value, int Min)> _stack = new();
        public void Push(int v) => _stack.Push((v, _stack.Count == 0 ? v : Math.Min(v, _stack.Peek().Min)));
        public void Pop() => _stack.Pop();
        public int Top() => _stack.Peek().Value;
        public int GetMin() => _stack.Peek().Min;
    }

    // Dictionary for O(1) lookup + linked list for O(1) reordering (front = most recent).
    private class LruCache(int capacity) : ILruCache
    {
        private readonly Dictionary<int, LinkedListNode<(int Key, int Value)>> _map = new();
        private readonly LinkedList<(int Key, int Value)> _order = new();

        public int Get(int key)
        {
            if (!_map.TryGetValue(key, out var node)) return -1;
            _order.Remove(node);
            _order.AddFirst(node);
            return node.Value.Value;
        }

        public void Put(int key, int value)
        {
            if (_map.TryGetValue(key, out var node)) _order.Remove(node);
            else if (_map.Count == capacity)
            {
                _map.Remove(_order.Last!.Value.Key);
                _order.RemoveLast();
            }
            _map[key] = _order.AddFirst((key, value));
        }
    }
}
