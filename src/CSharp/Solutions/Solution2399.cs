namespace LeetCode.Solutions;

public class Solution2399
{
    /// <summary>
    /// 2399. Check Distances Between Same Letters - Easy
    /// <a href="https://leetcode.com/problems/check-distances-between-same-letters">See the problem</a>
    /// </summary>
    public bool CheckDistances(string s, int[] distance)
    {
        // Remember the first index of each letter; on its second occurrence, check the gap.
        var first = new int[26];
        Array.Fill(first, -1);

        for (int i = 0; i < s.Length; i++)
        {
            int c = s[i] - 'a';

            if (first[c] == -1)
                first[c] = i;
            else if (i - first[c] - 1 != distance[c])
                return false;
        }

        return true;
    }
}
