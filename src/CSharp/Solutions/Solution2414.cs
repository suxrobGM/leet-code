namespace LeetCode.Solutions;

public class Solution2414
{
    /// <summary>
    /// 2414. Length of the Longest Alphabetical Continuous Substring - Medium
    /// <a href="https://leetcode.com/problems/length-of-the-longest-alphabetical-continuous-substring">See the problem</a>
    /// </summary>
    public int LongestContinuousSubstring(string s)
    {
        int longest = 1;
        int current = 1;

        for (int i = 1; i < s.Length; i++)
        {
            // A run continues only while each letter is the direct successor of the previous one.
            current = s[i] - s[i - 1] == 1 ? current + 1 : 1;
            longest = Math.Max(longest, current);
        }

        return longest;
    }
}
