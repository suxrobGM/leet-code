namespace LeetCode.Solutions;

public class Solution2405
{
    /// <summary>
    /// 2405. Optimal Partition of String - Medium
    /// <a href="https://leetcode.com/problems/optimal-partition-of-string">See the problem</a>
    /// </summary>
    public int PartitionString(string s)
    {
        // Greedy: extend the current substring as long as possible,
        // cutting only when a character repeats. A bitmask tracks the letters in use.
        int seen = 0, parts = 1;

        foreach (char c in s)
        {
            int bit = 1 << (c - 'a');

            if ((seen & bit) != 0)
            {
                parts++;
                seen = 0;
            }

            seen |= bit;
        }

        return parts;
    }
}
