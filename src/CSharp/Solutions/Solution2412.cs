namespace LeetCode.Solutions;

public class Solution2412
{
    /// <summary>
    /// 2412. Minimum Money Required Before Transactions - Hard
    /// <a href="https://leetcode.com/problems/minimum-money-required-before-transactions">See the problem</a>
    /// </summary>
    public long MinimumMoney(int[][] transactions)
    {
        long totalLoss = 0;
        int maxExtra = 0;

        foreach (var transaction in transactions)
        {
            int cost = transaction[0];
            int cashback = transaction[1];

            totalLoss += Math.Max(cost - cashback, 0);

            // In the worst order, every losing transaction runs before the current one.
            // - Losing: its own loss is already in totalLoss, so needing cost on top of
            //   the other losses adds cost - (cost - cashback) = cashback.
            // - Otherwise: it is not in totalLoss, so it adds its full cost.
            maxExtra = Math.Max(maxExtra, Math.Min(cost, cashback));
        }

        return totalLoss + maxExtra;
    }
}
