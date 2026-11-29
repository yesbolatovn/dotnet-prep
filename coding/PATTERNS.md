# Algorithms cheat sheet

```bash
cd coding
dotnet run -- list                    # all problems
dotnet run -- arrays                  # one topic
dotnet run -- two-sum                 # one problem
dotnet run -- two-sum --solution      # run the reference solution
```

Write code in `Exercises/`; reference answers with complexity notes are in `Solutions/`.

## How to answer in the interview

1. **Repeat** the problem and ask: empty input? duplicates? negatives? sorted? size?
2. Work **one example** by hand.
3. Say the **brute force** and its complexity.
4. Improve it, and say the new complexity **before** coding.
5. Code while talking.
6. **Test** with a normal case and an edge case.

Stuck? Ask: would sorting help? A hash set? Two pointers? What am I recomputing?

## Recognize the pattern

| If the problem says... | Think | Practice |
|---|---|---|
| "seen before", "find pair", "count" | HashSet / Dictionary | two-sum, group-anagrams |
| sorted array, pair, palindrome | two pointers | three-sum, container-water |
| longest/shortest substring or subarray | sliding window | longest-substring |
| sorted + find; "O(log n)" | binary search | search-rotated |
| matching, "next greater" | stack | daily-temperatures |
| top/kth largest | heap (`PriorityQueue`) | kth-largest |
| overlapping ranges | sort by start | merge-intervals |
| linked list | dummy node, slow/fast | merge-lists, has-cycle |
| tree | recursion (DFS) or queue (BFS) | level-order, validate-bst |
| grid, connections | DFS/BFS with visited | number-of-islands |
| dependencies, ordering | topological sort | course-schedule |
| "all combinations" | backtracking | subsets, permutations |
| "max/min/number of ways" | dynamic programming | coin-change |

## Big-O

| n up to | Acceptable |
|---|---|
| 20 | O(2^n) |
| 1,000 | O(n²) |
| 100,000+ | O(n log n) or O(n) |

Binary search O(log n). Sorting O(n log n). Hash lookup O(1) average. Recursion uses O(depth) stack space.

## Sorting

| Algorithm | Average | Worst | Space | Stable |
|---|---|---|---|---|
| Bubble / insertion | O(n²) | O(n²) | O(1) | yes |
| Merge sort | O(n log n) | O(n log n) | O(n) | yes |
| Quick sort | O(n log n) | O(n²) | O(log n) | no |
| Heap sort | O(n log n) | O(n log n) | O(1) | no |

`Array.Sort` / `List.Sort` are introspective sorts and **not stable**; LINQ `OrderBy` **is** stable.

Be ready to write merge sort from memory:

```csharp
static int[] MergeSort(int[] a)
{
    if (a.Length <= 1) return a;
    int[] l = MergeSort(a[..(a.Length / 2)]), r = MergeSort(a[(a.Length / 2)..]);
    var result = new int[a.Length];
    for (int i = 0, x = 0, y = 0; i < result.Length; i++)
        result[i] = y >= r.Length || (x < l.Length && l[x] <= r[y]) ? l[x++] : r[y++];
    return result;
}
```

## C# you should type without thinking

```csharp
var map = new Dictionary<char, int>();
map[c] = map.GetValueOrDefault(c) + 1;
if (map.TryGetValue(c, out var n)) { }
var set = new HashSet<int>();  bool isNew = set.Add(5);
var stack = new Stack<int>();  stack.Push(1); stack.Peek(); stack.Pop();
var queue = new Queue<int>();  queue.Enqueue(1); queue.Dequeue();
var heap = new PriorityQueue<string, int>();  heap.Enqueue("x", 3); heap.Dequeue();  // smallest priority first
Array.Sort(arr);  Array.Sort(pairs, (a, b) => a[0].CompareTo(b[0]));
new string(s.Reverse().ToArray());
char.IsLetterOrDigit(c);  int digit = c - '0';  int letter = c - 'a';
var sb = new StringBuilder();  sb.Append('a');
int.MaxValue; long.MinValue; arr[^1]; arr[1..3];
```

Traps: integer overflow (use `long`), integer division, off-by-one, empty input, modifying a list while iterating.

## FizzBuzz and friends

Warm-ups still appear: FizzBuzz, reverse a string without `Reverse`, primality test, Fibonacci iteratively. Write each once on paper.

## LeetCode equivalents

Solve ours first, then the LeetCode version to be timed on hidden tests. Inputs and rules can differ a little.
`square-sticks` and the other `bugfix` drills have no equivalent listed.

| Ours | LeetCode | Level |
|---|---|---|
| `missing-integer` | [41. first-missing-positive](https://leetcode.com/problems/first-missing-positive/) (LeetCode also demands O(1) extra space) | Hard |
| `two-sum` | [1. two-sum](https://leetcode.com/problems/two-sum/) | Easy |
| `contains-duplicate` | [217. contains-duplicate](https://leetcode.com/problems/contains-duplicate/) | Easy |
| `valid-anagram` | [242. valid-anagram](https://leetcode.com/problems/valid-anagram/) | Easy |
| `first-unique-char` | [387. first-unique-character-in-a-string](https://leetcode.com/problems/first-unique-character-in-a-string/) | Easy |
| `group-anagrams` | [49. group-anagrams](https://leetcode.com/problems/group-anagrams/) | Medium |
| `top-k-frequent` | [347. top-k-frequent-elements](https://leetcode.com/problems/top-k-frequent-elements/) | Medium |
| `product-except-self` | [238. product-of-array-except-self](https://leetcode.com/problems/product-of-array-except-self/) | Medium |
| `max-subarray` | [53. maximum-subarray](https://leetcode.com/problems/maximum-subarray/) | Medium |
| `best-time-stock` | [121. best-time-to-buy-and-sell-stock](https://leetcode.com/problems/best-time-to-buy-and-sell-stock/) | Easy |
| `merge-intervals` | [56. merge-intervals](https://leetcode.com/problems/merge-intervals/) | Medium |
| `longest-consecutive` | [128. longest-consecutive-sequence](https://leetcode.com/problems/longest-consecutive-sequence/) | Medium |
| `valid-palindrome` | [125. valid-palindrome](https://leetcode.com/problems/valid-palindrome/) | Easy |
| `move-zeroes` | [283. move-zeroes](https://leetcode.com/problems/move-zeroes/) | Easy |
| `three-sum` | [15. 3sum](https://leetcode.com/problems/3sum/) | Medium |
| `container-water` | [11. container-with-most-water](https://leetcode.com/problems/container-with-most-water/) | Medium |
| `longest-substring` | [3. longest-substring-without-repeating-characters](https://leetcode.com/problems/longest-substring-without-repeating-characters/) | Medium |
| `binary-search` | [704. binary-search](https://leetcode.com/problems/binary-search/) | Easy |
| `search-rotated` | [33. search-in-rotated-sorted-array](https://leetcode.com/problems/search-in-rotated-sorted-array/) | Medium |
| `valid-parentheses` | [20. valid-parentheses](https://leetcode.com/problems/valid-parentheses/) | Easy |
| `min-stack` | [155. min-stack](https://leetcode.com/problems/min-stack/) | Medium |
| `daily-temperatures` | [739. daily-temperatures](https://leetcode.com/problems/daily-temperatures/) | Medium |
| `reverse-list` | [206. reverse-linked-list](https://leetcode.com/problems/reverse-linked-list/) | Easy |
| `merge-lists` | [21. merge-two-sorted-lists](https://leetcode.com/problems/merge-two-sorted-lists/) | Easy |
| `has-cycle` | [141. linked-list-cycle](https://leetcode.com/problems/linked-list-cycle/) | Easy |
| `kth-largest` | [215. kth-largest-element-in-an-array](https://leetcode.com/problems/kth-largest-element-in-an-array/) | Medium |
| `lru-cache` | [146. lru-cache](https://leetcode.com/problems/lru-cache/) | Medium |
| `max-depth` | [104. maximum-depth-of-binary-tree](https://leetcode.com/problems/maximum-depth-of-binary-tree/) | Easy |
| `invert-tree` | [226. invert-binary-tree](https://leetcode.com/problems/invert-binary-tree/) | Easy |
| `level-order` | [102. binary-tree-level-order-traversal](https://leetcode.com/problems/binary-tree-level-order-traversal/) | Medium |
| `validate-bst` | [98. validate-binary-search-tree](https://leetcode.com/problems/validate-binary-search-tree/) | Medium |
| `number-of-islands` | [200. number-of-islands](https://leetcode.com/problems/number-of-islands/) | Medium |
| `course-schedule` | [207. course-schedule](https://leetcode.com/problems/course-schedule/) | Medium |
| `subsets` | [78. subsets](https://leetcode.com/problems/subsets/) | Medium |
| `permutations` | [46. permutations](https://leetcode.com/problems/permutations/) | Medium |
| `climbing-stairs` | [70. climbing-stairs](https://leetcode.com/problems/climbing-stairs/) | Easy |
| `house-robber` | [198. house-robber](https://leetcode.com/problems/house-robber/) | Medium |
| `coin-change` | [322. coin-change](https://leetcode.com/problems/coin-change/) | Medium |
| `increasing-subsequence` | [300. longest-increasing-subsequence](https://leetcode.com/problems/longest-increasing-subsequence/) | Medium |

Also for the warm-ups above: [412. Fizz Buzz](https://leetcode.com/problems/fizz-buzz/), [912. Sort an Array](https://leetcode.com/problems/sort-an-array/) (write merge sort).
