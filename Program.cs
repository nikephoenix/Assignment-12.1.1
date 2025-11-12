/* Given two strings ransomNote and magazine, return true if ransomNote can be constructed by using the letters from magazine and false otherwise.

Each letter in magazine can only be used once in ransomNote.

Example 1:

Input: ransomNote = "a", magazine = "b"

Output: false

Example 2:

Input: ransomNote = "aa", magazine = "ab"

Output: false

Example 3:

Input: ransomNote = "aa", magazine = "aab"

Output: true*/

using System;

public class RansomNoteSolution
{
    public bool CanConstruct(string ransomNote, string magazine)
    {
        int[] charCount = new int[26];

        // Count each letter in the magazine
        foreach (char c in magazine)
        {
            charCount[c - 'a']++;
        }

        // Subtract counts for each letter in ransomNote
        foreach (char c in ransomNote)
        {
            charCount[c - 'a']--;
            if (charCount[c - 'a'] < 0)
            {
                // Means we used more of this letter than available
                return false;
            }
        }

        return true;
    }
}

public class Program
{
    public static void Main()
    {
        RansomNoteSolution solution = new RansomNoteSolution();

        string ransomNote1 = "a", magazine1 = "b";
        Console.WriteLine($"Input: ransomNote = \"{ransomNote1}\", magazine = \"{magazine1}\"");
        Console.WriteLine("Output: " + solution.CanConstruct(ransomNote1, magazine1)); // false
        Console.WriteLine();

        string ransomNote2 = "aa", magazine2 = "ab";
        Console.WriteLine($"Input: ransomNote = \"{ransomNote2}\", magazine = \"{magazine2}\"");
        Console.WriteLine("Output: " + solution.CanConstruct(ransomNote2, magazine2)); // false
        Console.WriteLine();

        string ransomNote3 = "aa", magazine3 = "aab";
        Console.WriteLine($"Input: ransomNote = \"{ransomNote3}\", magazine = \"{magazine3}\"");
        Console.WriteLine("Output: " + solution.CanConstruct(ransomNote3, magazine3)); // true
    }
}

