namespace LeetCode.Solutions;

public class Solution2402
{
    /// <summary>
    /// 2402. Meeting Rooms III - Hard
    /// <a href="https://leetcode.com/problems/meeting-rooms-iii">See the problem</a>
    /// </summary>
    public int MostBooked(int n, int[][] meetings)
    {
        // Two heaps: free rooms ordered by index, busy rooms ordered by (end time, index).
        // Process meetings by start time; if no room is free, delay the meeting
        // until the earliest-ending room is released, keeping its duration.
        Array.Sort(meetings, (a, b) => a[0].CompareTo(b[0]));

        var free = new PriorityQueue<int, int>();
        var busy = new PriorityQueue<int, (long End, int Room)>();
        var count = new int[n];

        for (int i = 0; i < n; i++)
            free.Enqueue(i, i);

        foreach (var meeting in meetings)
        {
            // Delayed end times can exceed the int range.
            long start = meeting[0];
            long duration = meeting[1] - meeting[0];

            while (busy.TryPeek(out _, out var next) && next.End <= start)
            {
                int released = busy.Dequeue();
                free.Enqueue(released, released);
            }

            if (!free.TryDequeue(out int room, out _))
            {
                busy.TryDequeue(out room, out var earliest);
                start = earliest.End;
            }

            count[room]++;
            busy.Enqueue(room, (start + duration, room));
        }

        // First maximum wins, so ties resolve to the lowest room number.
        int best = 0;
        for (int i = 1; i < n; i++)
        {
            if (count[i] > count[best])
                best = i;
        }

        return best;
    }
}
