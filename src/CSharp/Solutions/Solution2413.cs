namespace LeetCode.Solutions;

public class Solution2413
{
    /// <summary>
    /// 2413. Smallest Even Multiple - Easy
    /// <a href="https://leetcode.com/problems/smallest-even-multiple">See the problem</a>
    /// </summary>
    public int SmallestEvenMultiple(int n)
    {
        // An even n is already a multiple of 2; an odd n shares no factor with 2, so the LCM is 2n.
        return n % 2 == 0 ? n : n * 2;
    }
}
