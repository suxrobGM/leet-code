namespace LeetCode.Solutions;

public class Solution2406
{
    /// <summary>
    /// 2406. Divide Intervals Into Minimum Number of Groups - Medium
    /// <a href="https://leetcode.com/problems/divide-intervals-into-minimum-number-of-groups">See the problem</a>
    /// </summary>
    public int MinGroups(int[][] intervals)
    {
        // The answer is the maximum number of intervals overlapping at any point.
        // Sweep starts in order, reusing a group whenever the earliest unmatched end
        // is strictly before the current start (intervals are inclusive).
        var starts = intervals.Select(i => i[0]).ToArray();
        var ends = intervals.Select(i => i[1]).ToArray();

        Array.Sort(starts);
        Array.Sort(ends);

        int groups = 0, end = 0;

        foreach (int start in starts)
        {
            if (start > ends[end])
                end++;
            else
                groups++;
        }

        return groups;
    }
}
