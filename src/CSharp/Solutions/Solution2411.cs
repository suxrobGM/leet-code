namespace LeetCode.Solutions;

public class Solution2411
{
    /// <summary>
    /// 2411. Smallest Subarrays With Maximum Bitwise OR - Medium
    /// <a href="https://leetcode.com/problems/smallest-subarrays-with-maximum-bitwise-or">See the problem</a>
    /// </summary>
    public int[] SmallestSubarrays(int[] nums)
    {
        const int Bits = 30; // nums[i] <= 10^9 < 2^30

        int n = nums.Length;
        var answer = new int[n];

        // nearest[b] = closest index >= i whose number has bit b set.
        // The default of 0 never extends the subarray, so unseen bits need no special case.
        var nearest = new int[Bits];

        for (int i = n - 1; i >= 0; i--)
        {
            int end = i;

            // The maximum OR from i contains every bit seen so far,
            // so the subarray must reach the nearest occurrence of each one.
            for (int bit = 0; bit < Bits; bit++)
            {
                if ((nums[i] >> bit & 1) == 1)
                {
                    nearest[bit] = i;
                }

                end = Math.Max(end, nearest[bit]);
            }

            answer[i] = end - i + 1;
        }

        return answer;
    }
}
