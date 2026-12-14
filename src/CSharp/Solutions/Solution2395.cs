namespace LeetCode.Solutions;

public class Solution2395
{
    /// <summary>
    /// 2395. Find Subarrays With Equal Sum - Easy
    /// <a href="https://leetcode.com/problems/find-subarrays-with-equal-sum">See the problem</a>
    /// </summary>
    public bool FindSubarrays(int[] nums)
    {
        // Track sums of every length-2 subarray; a repeat means two distinct starts share a sum.
        var seen = new HashSet<int>();

        for (int i = 1; i < nums.Length; i++)
        {
            if (!seen.Add(nums[i - 1] + nums[i]))
                return true;
        }

        return false;
    }
}
