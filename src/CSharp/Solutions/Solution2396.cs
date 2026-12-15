namespace LeetCode.Solutions;

public class Solution2396
{
    /// <summary>
    /// 2396. Strictly Palindromic Number - Medium
    /// <a href="https://leetcode.com/problems/strictly-palindromic-number">See the problem</a>
    /// </summary>
    public bool IsStrictlyPalindromic(int n)
    {
        // For n >= 4, in base n - 2 we get n = 1 * (n - 2) + 2, i.e. "12", which is never a palindrome.
        // (n = 4 in base 2 is "100", also not a palindrome.) So no n >= 4 is strictly palindromic.
        return false;
    }
}
