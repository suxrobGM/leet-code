namespace LeetCode.Solutions;

public class Solution2397
{
    /// <summary>
    /// 2397. Maximum Rows Covered by Columns - Medium
    /// <a href="https://leetcode.com/problems/maximum-rows-covered-by-columns">See the problem</a>
    /// </summary>
    public int MaximumRows(int[][] matrix, int numSelect)
    {
        // Try every set of exactly numSelect columns as a bitmask (at most 2^12 masks).
        // A row is covered when all of its 1 bits are inside the selected set.
        int cols = matrix[0].Length;
        var rowMasks = new int[matrix.Length];

        for (int i = 0; i < matrix.Length; i++)
        {
            for (int j = 0; j < cols; j++)
                rowMasks[i] |= matrix[i][j] << j;
        }

        int best = 0;
        for (int selected = 0; selected < 1 << cols; selected++)
        {
            if (int.PopCount(selected) != numSelect)
                continue;

            int covered = 0;
            foreach (int row in rowMasks)
            {
                if ((row & ~selected) == 0)
                    covered++;
            }

            best = Math.Max(best, covered);
        }

        return best;
    }
}
