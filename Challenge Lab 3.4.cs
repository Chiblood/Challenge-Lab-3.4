/* Challenge Lab 3.4
4. You are given a string s consisting only of uppercase English letters.

You can apply some operations to this string where, in one operation, you can remove any occurrence of one of the substrings "AB" or "CD" from s.

Return the minimum possible length of the resulting string that you can obtain.

Note that the string concatenates after removing the substring and could produce new "AB" or "CD" substrings.

**Hint : Use Replace method of string.

Example 1:
Input: s = "ABFCACDB"
Output: 2

Explanation: We can do the following operations:
- Remove the substring "ABFCACDB", so s = "FCACDB".
- Remove the substring "FCACDB", so s = "FCAB".
- Remove the substring "FCAB", so s = "FC".
So the resulting length of the string is 2.
It can be shown that it is the minimum length that we can obtain.

Example 2:
Input: s = "ACBBD"
Output: 5
Explanation: We cannot do any operations on the string so the length remains the same.

Hint: Sliding Window, Two Pointers, Stack
*/
public class Solution
{
    public int MinLength(string s)
    {
        string prev;
        do
        {
            prev = s;
            s = s.Replace("AB", "").Replace("CD", "");
        } while (s.Length != prev.Length);
        return s.Length;
    }
    public static void Main(string[] args)
    {
        string input = GetUserInput("Enter a string: ");
        Solution solution = new Solution();
        int result = solution.MinLength(input);
        Console.WriteLine($"The minimum length of the resulting string is: {result}");
    }
    /// <summary> Prompts the user for input and ensures a non-empty string is returned. This is the non-generic overload.</summary>
    /// <param name="prompt">The message to display to the user.</param>
    /// <returns>A non-null, non-whitespace string from the user.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the prompt is null.</exception>
    private static string GetUserInput(string prompt)
    {
        string? input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        } while (string.IsNullOrWhiteSpace(input));
        return input;
    }
}