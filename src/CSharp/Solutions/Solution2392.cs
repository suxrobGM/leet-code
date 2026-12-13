namespace LeetCode.Solutions;

public class Solution2392
{
    /// <summary>
    /// 2392. Build a Matrix With Conditions - Hard
    /// <a href="https://leetcode.com/problems/build-a-matrix-with-conditions">See the problem</a>
    /// </summary>
    public int[][] BuildMatrix(int k, int[][] rowConditions, int[][] colConditions)
    {
        // Rows and columns are independent: topologically sort each, then
        // place number i at (its row position, its column position).
        var rowPosition = TopologicalPositions(k, rowConditions);
        var colPosition = TopologicalPositions(k, colConditions);

        if (rowPosition is null || colPosition is null)
            return [];

        var matrix = new int[k][];
        for (int i = 0; i < k; i++)
            matrix[i] = new int[k];

        for (int num = 1; num <= k; num++)
            matrix[rowPosition[num]][colPosition[num]] = num;

        return matrix;
    }

    /// <summary>
    /// Kahn's algorithm. Returns position[num] in topological order, or null if there is a cycle.
    /// </summary>
    private static int[] TopologicalPositions(int k, int[][] conditions)
    {
        var graph = new List<int>[k + 1];
        var inDegree = new int[k + 1];

        for (int i = 1; i <= k; i++)
            graph[i] = [];

        foreach (var condition in conditions)
        {
            graph[condition[0]].Add(condition[1]);
            inDegree[condition[1]]++;
        }

        var queue = new Queue<int>();
        for (int i = 1; i <= k; i++)
        {
            if (inDegree[i] == 0)
                queue.Enqueue(i);
        }

        var position = new int[k + 1];
        int index = 0;

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            position[node] = index++;

            foreach (int next in graph[node])
            {
                if (--inDegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return index == k ? position : null;
    }
}
