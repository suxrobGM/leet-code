namespace LeetCode.Solutions;

public class Solution2407
{
    /// <summary>
    /// 2407. Longest Increasing Subsequence II - Hard
    /// <a href="https://leetcode.com/problems/longest-increasing-subsequence-ii">See the problem</a>
    /// </summary>
    public int LengthOfLIS(int[] nums, int k)
    {
        // Max segment tree indexed by value: tree[size + v] holds the longest valid
        // subsequence ending in v. Each num extends the best one ending in [num - k, num - 1].
        int size = nums.Max() + 1;
        var tree = new int[2 * size];
        int longest = 0;

        foreach (int num in nums)
        {
            int length = Query(Math.Max(0, num - k), num) + 1;
            Update(num, length);
            longest = Math.Max(longest, length);
        }

        return longest;

        // Maximum over the half-open value range [left, right).
        int Query(int left, int right)
        {
            int max = 0;

            for (left += size, right += size; left < right; left >>= 1, right >>= 1)
            {
                if ((left & 1) == 1)
                    max = Math.Max(max, tree[left++]);

                if ((right & 1) == 1)
                    max = Math.Max(max, tree[--right]);
            }

            return max;
        }

        void Update(int value, int length)
        {
            for (int i = value + size; i > 0 && tree[i] < length; i >>= 1)
                tree[i] = length;
        }
    }
}
