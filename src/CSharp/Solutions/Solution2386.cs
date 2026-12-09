namespace LeetCode.Solutions;

public class Solution2386
{
    /// <summary>
    /// 2386. Find the K-Sum of an Array - Hard
    /// <a href="https://leetcode.com/problems/find-the-k-sum-of-an-array">See the problem</a>
    /// </summary>
    public long KSum(int[] nums, int k)
    {
        long maxSum = 0;
        var magnitudes = new int[nums.Length];
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > 0)
                maxSum += nums[i];

            magnitudes[i] = Math.Abs(nums[i]);
        }

        if (k == 1)
            return maxSum;

        Array.Sort(magnitudes);

        // Flipping an element's inclusion from the maximum costs its magnitude.
        // The empty set of flips already accounts for the first rank.
        var queue = new PriorityQueue<(long Loss, int LastIndex), long>();
        queue.Enqueue((magnitudes[0], 0), magnitudes[0]);

        for (int rank = 2; rank < k; rank++)
        {
            var (loss, lastIndex) = queue.Dequeue();
            int nextIndex = lastIndex + 1;
            if (nextIndex == magnitudes.Length)
                continue;

            // Append the next index or replace the largest index with it.
            // These two moves generate each nonempty subset of indices once.
            long appendedLoss = loss + magnitudes[nextIndex];
            long replacedLoss = appendedLoss - magnitudes[lastIndex];
            queue.Enqueue((appendedLoss, nextIndex), appendedLoss);
            queue.Enqueue((replacedLoss, nextIndex), replacedLoss);
        }

        return maxSum - queue.Dequeue().Loss;
    }
}
