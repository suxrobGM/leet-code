namespace LeetCode.Solutions;

public class Solution2383
{
    /// <summary>
    /// 2383. Minimum Hours of Training to Win a Competition - Easy
    /// <a href="https://leetcode.com/problems/minimum-hours-of-training-to-win-a-competition">See the problem</a>
    /// </summary>
    public int MinNumberOfHours(int initialEnergy, int initialExperience, int[] energy, int[] experience)
    {
        // Start with enough energy to have one point left after the final match.
        int trainingHours = Math.Max(0, energy.Sum() + 1 - initialEnergy);
        int currentExperience = initialExperience;

        foreach (int opponentExperience in experience)
        {
            // Count any experience shortfall toward the training done before the competition.
            int additionalHours = Math.Max(0, opponentExperience + 1 - currentExperience);
            trainingHours += additionalHours;
            currentExperience += additionalHours + opponentExperience;
        }

        return trainingHours;
    }
}
