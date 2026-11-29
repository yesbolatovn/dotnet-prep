namespace Dsa;

public class ListNode(int val, ListNode? next = null)
{
    public int Val = val;
    public ListNode? Next = next;
}

public class TreeNode(int val, TreeNode? left = null, TreeNode? right = null)
{
    public int Val = val;
    public TreeNode? Left = left;
    public TreeNode? Right = right;
}

public interface IMinStack
{
    void Push(int value);
    void Pop();
    int Top();
    int GetMin();
}

public interface ILruCache
{
    int Get(int key);              // -1 when the key is missing
    void Put(int key, int value);
}
