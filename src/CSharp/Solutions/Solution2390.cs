namespace LeetCode.Solutions;

public class Solution2390
{
    /// <summary>
    /// 2390. Removing Stars From a String - Medium
    /// <a href="https://leetcode.com/problems/removing-stars-from-a-string">See the problem</a>
    /// </summary>
    public string RemoveStars(string s)
    {
        var remaining = new char[s.Length];
        int length = 0;

        foreach (char character in s)
        {
            if (character == '*')
                length--;
            else
                remaining[length++] = character;
        }

        return new string(remaining, 0, length);
    }
}
