namespace LeetCode.Solutions;

public class Solution2404
{
    /// <summary>
    /// 2404. Most Frequent Even Element - Easy
    /// <a href="https://leetcode.com/problems/most-frequent-even-element">See the problem</a>
    /// </summary>
    public int MostFrequentEven(int[] nums)
    {
        // Count even values, updating the best on the fly.
        // Ties resolve to the smaller value.
        var count = new Dictionary<int, int>();
        int best = -1, bestCount = 0;

        foreach (int num in nums)
        {
            if (num % 2 != 0)
                continue;

            int current = count.GetValueOrDefault(num) + 1;
            count[num] = current;

            if (current > bestCount || (current == bestCount && num < best))
            {
                best = num;
                bestCount = current;
            }
        }

        return best;
    }
}
