namespace LeetCode.Solutions;

public class Solution2391
{
    /// <summary>
    /// 2391. Minimum Amount of Time to Collect Garbage - Medium
    /// <a href="https://leetcode.com/problems/minimum-amount-of-time-to-collect-garbage">See the problem</a>
    /// </summary>
    public int GarbageCollection(string[] garbage, int[] travel)
    {
        int collectionTime = 0;
        int travelTime = 0;
        int metalTravel = 0;
        int paperTravel = 0;
        int glassTravel = 0;

        for (int house = 0; house < garbage.Length; house++)
        {
            if (house > 0)
                travelTime += travel[house - 1];

            collectionTime += garbage[house].Length;

            // Each truck only needs to reach the last house with its garbage type.
            foreach (char unit in garbage[house])
            {
                switch (unit)
                {
                    case 'M':
                        metalTravel = travelTime;
                        break;
                    case 'P':
                        paperTravel = travelTime;
                        break;
                    case 'G':
                        glassTravel = travelTime;
                        break;
                }
            }
        }

        return collectionTime + metalTravel + paperTravel + glassTravel;
    }
}
