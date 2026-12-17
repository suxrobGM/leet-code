namespace LeetCode.Solutions;

public class Solution2398
{
    /// <summary>
    /// 2398. Maximum Number of Robots Within Budget - Hard
    /// <a href="https://leetcode.com/problems/maximum-number-of-robots-within-budget">See the problem</a>
    /// </summary>
    public int MaximumRobots(int[] chargeTimes, int[] runningCosts, long budget)
    {
        // Sliding window over consecutive robots. The deque holds indices with decreasing
        // charge times, so its front is always the window's maximum charge time.
        var maxCharges = new LinkedList<int>();
        long costSum = 0;
        int best = 0;
        int left = 0;

        for (int right = 0; right < chargeTimes.Length; right++)
        {
            costSum += runningCosts[right];

            while (maxCharges.Count > 0 && chargeTimes[maxCharges.Last!.Value] <= chargeTimes[right])
                maxCharges.RemoveLast();
            maxCharges.AddLast(right);

            // Shrink until the window fits the budget (an empty window always does).
            while (left <= right && chargeTimes[maxCharges.First!.Value] + (right - left + 1) * costSum > budget)
            {
                if (maxCharges.First.Value == left)
                    maxCharges.RemoveFirst();

                costSum -= runningCosts[left];
                left++;
            }

            best = Math.Max(best, right - left + 1);
        }

        return best;
    }
}
