using System;
using System.Collections.Generic;

public static class LongestSubstring
{
    
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static int LengthOfLongestSubstring(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        if (s.Length == 1) return 1;

        int[] charIndex = new int[128]; 
        Array.Fill(charIndex, -1);

        int maxLength = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char c = s[right];

            if (charIndex[c] >= left)
            {
                left = charIndex[c] + 1;
            }

            charIndex[c] = right;
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }

    // Return the actual substring (not just length)
    public static string GetLongestSubstring(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        if (s.Length == 1) return s;

        int[] charIndex = new int[128];
        Array.Fill(charIndex, -1);

        int maxLength = 0;
        int start = 0;
        int left = 0;

        for (int right = 0; right < s.Length; right++)
        {
            char c = s[right];

            if (charIndex[c] >= left)
            {
                left = charIndex[c] + 1;
            }

            charIndex[c] = right;

            if (right - left + 1 > maxLength)
            {
                maxLength = right - left + 1;
                start = left;
            }
        }

        return s.Substring(start, maxLength);
    }
}