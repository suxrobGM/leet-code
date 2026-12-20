namespace LeetCode.Solutions;

public class Solution2401
{
    /// <summary>
    /// 2401. Longest Nice Subarray - Medium
    /// <a href="https://leetcode.com/problems/longest-nice-subarray">See the problem</a>
    /// </summary>
    public int LongestNiceSubarray(int[] nums)
    {
        // Sliding window: a window is nice iff no bit is set in more than one element,
        // so the OR of the window equals the sum of its elements' bits.
        // Shrink from the left (XOR out) until the new number shares no bits with the window.
        int used = 0, left = 0, best = 0;

        for (int right = 0; right < nums.Length; right++)
        {
            while ((used & nums[right]) != 0)
                used ^= nums[left++];

            used |= nums[right];
            best = Math.Max(best, right - left + 1);
        }

        return best;
    }
}
