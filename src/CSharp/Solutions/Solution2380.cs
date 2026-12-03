namespace LeetCode.Solutions;

public class Solution2380
{
    /// <summary>
    /// 2380. Time Needed to Rearrange a Binary String - Medium
    /// <a href="https://leetcode.com/problems/time-needed-to-rearrange-a-binary-string">See the problem</a>
    /// </summary>
    public int SecondsToRemoveOccurrences(string s)
    {
        int zeroCount = 0;
        int seconds = 0;

        foreach (char bit in s)
        {
            if (bit == '0')
            {
                zeroCount++;
            }
            else if (zeroCount > 0)
            {
                // This one must cross every preceding zero and finish after the previous moving one.
                seconds = Math.Max(zeroCount, seconds + 1);
            }
        }

        return seconds;
    }
}
