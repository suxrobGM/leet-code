namespace LeetCode.Solutions;

public class Solution2389
{
    /// <summary>
    /// 2389. Longest Subsequence With Limited Sum - Easy
    /// <a href="https://leetcode.com/problems/longest-subsequence-with-limited-sum">See the problem</a>
    /// </summary>
    public int[] AnswerQueries(int[] nums, int[] queries)
    {
        var prefixSums = (int[])nums.Clone();
        Array.Sort(prefixSums);

        // The k smallest elements give the minimum sum for a subsequence of length k.
        for (int i = 1; i < prefixSums.Length; i++)
            prefixSums[i] += prefixSums[i - 1];

        var answers = new int[queries.Length];
        for (int i = 0; i < queries.Length; i++)
        {
            int index = Array.BinarySearch(prefixSums, queries[i]);
            answers[i] = index >= 0 ? index + 1 : ~index;
        }

        return answers;
    }
}
