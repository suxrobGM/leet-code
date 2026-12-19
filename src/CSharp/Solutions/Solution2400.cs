namespace LeetCode.Solutions;

public class Solution2400
{
    /// <summary>
    /// 2400. Number of Ways to Reach a Position After Exactly k Steps - Medium
    /// <a href="https://leetcode.com/problems/number-of-ways-to-reach-a-position-after-exactly-k-steps">See the problem</a>
    /// </summary>
    public int NumberOfWays(int startPos, int endPos, int k)
    {
        // With r right steps and k - r left steps: r - (k - r) = d, so r = (k + d) / 2.
        // The answer is C(k, r), valid only when d <= k and k + d is even.
        const int mod = 1_000_000_007;
        int d = Math.Abs(endPos - startPos);

        if (d > k || (k + d) % 2 != 0)
            return 0;

        int r = (k + d) / 2;

        // Build row k of Pascal's triangle in place.
        var row = new int[k + 1];
        row[0] = 1;

        for (int i = 1; i <= k; i++)
        {
            for (int j = Math.Min(i, r); j > 0; j--)
                row[j] = (row[j] + row[j - 1]) % mod;
        }

        return row[r];
    }
}
