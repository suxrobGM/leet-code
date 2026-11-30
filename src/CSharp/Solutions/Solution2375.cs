namespace LeetCode.Solutions;

public class Solution2375
{
    /// <summary>
    /// 2375. Construct Smallest Number From DI String - Medium
    /// <a href="https://leetcode.com/problems/construct-smallest-number-from-di-string">See the problem</a>
    /// </summary>
    public string SmallestNumber(string pattern)
    {
        return string.Create(pattern.Length + 1, pattern, static (digits, pattern) =>
        {
            int blockStart = 0;
            for (int blockEnd = 0; blockEnd < digits.Length; blockEnd++)
            {
                if (blockEnd < pattern.Length && pattern[blockEnd] == 'D')
                {
                    continue;
                }

                // Use the smallest available digits in descending order for this block.
                int digit = blockEnd + 1;
                for (int index = blockStart; index <= blockEnd; index++)
                {
                    digits[index] = (char)('0' + digit);
                    digit--;
                }

                blockStart = blockEnd + 1;
            }
        });
    }
}
