namespace LeetCode.Solutions;

public class Solution2374
{
    /// <summary>
    /// 2374. Node With Highest Edge Score - Medium
    /// <a href="https://leetcode.com/problems/node-with-highest-edge-score">See the problem</a>
    /// </summary>
    public int EdgeScore(int[] edges)
    {
        long[] scores = new long[edges.Length];
        for (int node = 0; node < edges.Length; node++)
        {
            scores[edges[node]] += node;
        }

        int bestNode = 0;
        for (int node = 1; node < scores.Length; node++)
        {
            if (scores[node] > scores[bestNode])
            {
                bestNode = node;
            }
        }

        return bestNode;
    }
}
