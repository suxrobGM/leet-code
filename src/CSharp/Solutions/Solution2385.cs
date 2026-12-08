using LeetCode.DataStructures;

namespace LeetCode.Solutions;

public class Solution2385
{
    /// <summary>
    /// 2385. Amount of Time for Binary Tree to Be Infected - Medium
    /// <a href="https://leetcode.com/problems/amount-of-time-for-binary-tree-to-be-infected">See the problem</a>
    /// </summary>
    public int AmountOfTime(TreeNode root, int start)
    {
        var parents = new Dictionary<TreeNode, TreeNode>();
        var stack = new Stack<TreeNode>();
        stack.Push(root);
        TreeNode startNode = null;

        while (stack.TryPop(out TreeNode node))
        {
            if (node.val == start)
                startNode = node;

            if (node.left != null)
            {
                parents[node.left] = node;
                stack.Push(node.left);
            }

            if (node.right != null)
            {
                parents[node.right] = node;
                stack.Push(node.right);
            }
        }

        // In a tree, the previously infected neighbor is the only way back.
        var queue = new Queue<(TreeNode Node, TreeNode Previous, int Minute)>();
        queue.Enqueue((startNode, null, 0));
        int elapsed = 0;

        while (queue.TryDequeue(out var infection))
        {
            var (node, previous, minute) = infection;
            elapsed = minute;
            int nextMinute = minute + 1;

            if (node.left != null && node.left != previous)
                queue.Enqueue((node.left, node, nextMinute));

            if (node.right != null && node.right != previous)
                queue.Enqueue((node.right, node, nextMinute));

            if (parents.TryGetValue(node, out TreeNode parent) && parent != previous)
                queue.Enqueue((parent, node, nextMinute));
        }

        return elapsed;
    }
}
