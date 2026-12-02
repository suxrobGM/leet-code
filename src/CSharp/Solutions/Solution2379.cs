namespace LeetCode.Solutions;

public class Solution2379
{
    /// <summary>
    /// 2379. Minimum Recolors to Get K Consecutive Black Blocks - Easy
    /// <a href="https://leetcode.com/problems/minimum-recolors-to-get-k-consecutive-black-blocks">See the problem</a>
    /// </summary>
    public int MinimumRecolors(string blocks, int k)
    {
        int whiteCount = 0;
        for (int i = 0; i < k; i++)
        {
            if (blocks[i] == 'W')
            {
                whiteCount++;
            }
        }

        int minimum = whiteCount;
        for (int i = k; i < blocks.Length && minimum > 0; i++)
        {
            if (blocks[i - k] == 'W')
            {
                whiteCount--;
            }

            if (blocks[i] == 'W')
            {
                whiteCount++;
            }

            minimum = Math.Min(minimum, whiteCount);
        }

        return minimum;
    }
}
