namespace LeetCode.Solutions;

public class Solution2409
{
    private static readonly int[] DaysInMonth = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

    /// <summary>
    /// 2409. Count Days Spent Together - Easy
    /// <a href="https://leetcode.com/problems/count-days-spent-together">See the problem</a>
    /// </summary>
    public int CountDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob)
    {
        // The stays overlap from the later arrival to the earlier departure, both days included.
        int start = Math.Max(DayOfYear(arriveAlice), DayOfYear(arriveBob));
        int end = Math.Min(DayOfYear(leaveAlice), DayOfYear(leaveBob));

        return Math.Max(0, end - start + 1);
    }

    // Converts an "MM-DD" date to its 1-based day number in a non-leap year.
    private static int DayOfYear(string date)
    {
        int month = int.Parse(date[..2]);
        int day = int.Parse(date[3..]);

        return DaysInMonth.Take(month - 1).Sum() + day;
    }
}
