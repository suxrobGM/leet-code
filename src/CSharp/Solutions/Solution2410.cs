namespace LeetCode.Solutions;

public class Solution2410
{
    /// <summary>
    /// 2410. Maximum Matching of Players With Trainers - Medium
    /// <a href="https://leetcode.com/problems/maximum-matching-of-players-with-trainers">See the problem</a>
    /// </summary>
    public int MatchPlayersAndTrainers(int[] players, int[] trainers)
    {
        Array.Sort(players);
        Array.Sort(trainers);

        int matched = 0;

        // Give each trainer, weakest first, to the weakest unmatched player.
        // A trainer who can't handle that player can't handle any of the remaining ones either.
        foreach (int capacity in trainers)
        {
            if (matched < players.Length && players[matched] <= capacity)
            {
                matched++;
            }
        }

        return matched;
    }
}
