namespace LeetCode.Solutions;

public class Solution2382
{
    /// <summary>
    /// 2382. Maximum Segment Sum After Removals - Hard
    /// <a href="https://leetcode.com/problems/maximum-segment-sum-after-removals">See the problem</a>
    /// </summary>
    public long[] MaximumSegmentSum(int[] nums, int[] removeQueries)
    {
        int n = nums.Length;
        var parent = new int[n];
        var sum = new long[n];
        var added = new bool[n];
        var result = new long[n];

        for (int i = 0; i < n; i++)
        {
            parent[i] = i;
        }

        int Find(int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }

        // Process removals in reverse: add elements back and union with neighbors.
        long maxSum = 0;

        for (int q = n - 1; q > 0; q--)
        {
            int i = removeQueries[q];
            added[i] = true;
            sum[i] = nums[i];

            if (i > 0 && added[i - 1])
            {
                int root = Find(i - 1);
                parent[root] = i;
                sum[i] += sum[root];
            }

            if (i < n - 1 && added[i + 1])
            {
                int root = Find(i + 1);
                parent[root] = i;
                sum[i] += sum[root];
            }

            maxSum = Math.Max(maxSum, sum[i]);
            result[q - 1] = maxSum;
        }

        return result;
    }
}
