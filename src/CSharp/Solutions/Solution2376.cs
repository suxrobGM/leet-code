namespace LeetCode.Solutions;

public class Solution2376
{
    /// <summary>
    /// 2376. Count Special Integers - Hard
    /// <a href="https://leetcode.com/problems/count-special-integers">See the problem</a>
    /// </summary>
    public int CountSpecialNumbers(int n)
    {
        string digits = n.ToString();
        int count = 0;
        int suffixCount = 1;

        // Count shorter numbers and compute the suffix count for a fixed first digit.
        for (int length = 1; length < digits.Length; length++)
        {
            count += 9 * suffixCount;
            suffixCount *= 10 - length;
        }

        int usedDigits = 0;
        for (int i = 0; i < digits.Length; i++)
        {
            if (i > 0)
            {
                suffixCount /= 10 - i;
            }

            int currentDigit = digits[i] - '0';
            int firstCandidate = i == 0 ? 1 : 0;

            // A smaller unused digit makes every distinct suffix valid.
            for (int digit = firstCandidate; digit < currentDigit; digit++)
            {
                if ((usedDigits & (1 << digit)) == 0)
                {
                    count += suffixCount;
                }
            }

            int currentBit = 1 << currentDigit;
            if ((usedDigits & currentBit) != 0)
            {
                return count;
            }

            usedDigits |= currentBit;
        }

        return count + 1; // Include n because all of its digits are distinct.
    }
}
