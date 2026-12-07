using System.Text;

namespace LeetCode.Solutions;

public class Solution2384
{
    /// <summary>
    /// 2384. Largest Palindromic Number - Medium
    /// <a href="https://leetcode.com/problems/largest-palindromic-number">See the problem</a>
    /// </summary>
    public string LargestPalindromic(string num)
    {
        int[] counts = new int[10];
        foreach (char digit in num)
            counts[digit - '0']++;

        StringBuilder palindrome = new(num.Length);
        char? middle = null;

        for (int digit = 9; digit >= 0; digit--)
        {
            char character = (char)('0' + digit);
            if (middle is null && counts[digit] % 2 != 0)
                middle = character;

            // Zero pairs can only go inside a nonzero pair.
            if (digit != 0 || palindrome.Length > 0)
                palindrome.Append(character, counts[digit] / 2);
        }

        int leftLength = palindrome.Length;
        if (leftLength == 0)
            return (middle ?? '0').ToString();

        if (middle is char center)
            palindrome.Append(center);

        for (int i = leftLength - 1; i >= 0; i--)
            palindrome.Append(palindrome[i]);

        return palindrome.ToString();
    }
}
