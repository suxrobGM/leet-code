namespace LeetCode.Solutions;

public class Solution2381
{
    /// <summary>
    /// 2381. Shifting Letters II - Medium
    /// <a href="https://leetcode.com/problems/shifting-letters-ii">See the problem</a>
    /// </summary>
    public string ShiftingLetters(string s, int[][] shifts)
    {
        int n = s.Length;
        var diff = new int[n + 1];

        // Difference array: mark range [start, end] with +1 (forward) or -1 (backward).
        foreach (var shift in shifts)
        {
            int delta = shift[2] == 1 ? 1 : -1;
            diff[shift[0]] += delta;
            diff[shift[1] + 1] -= delta;
        }

        var result = new char[n];
        int running = 0;

        for (int i = 0; i < n; i++)
        {
            running += diff[i];
            int offset = ((s[i] - 'a' + running) % 26 + 26) % 26;
            result[i] = (char)('a' + offset);
        }

        return new string(result);
    }
}
