class LongestRepeatingCharacterReplacement
{
    static void Main(string[] args)
    {
        string s = "BAAA";
        int k = 1;

        System.Console.WriteLine(MyFunction(s, k));
    }

    
}

//1# Soltion
//63ms, 61MB 12.99% 7.61%

// static int MyFunction(string s, int k)
// {
//     int maxLength = 0;
//     Dictionary<int, int> hashtable = new Dictionary<int, int>();
//     hashtable.Add(s[0], 1);
//     int l = 0;
//     int r = 1;

//     int hashtableLength = 1;

//     while (r < s.Length)
//     {
//         int mostFrequent = hashtable.Values.Max();

//         if (hashtableLength - mostFrequent <= k)
//         {

//             if (hashtableLength > maxLength)
//             {
//                 maxLength = hashtableLength;
//             }

//             if (!hashtable.TryAdd(s[r], 1))
//             {
//                 hashtable[s[r]]++;
//             }
//             hashtableLength++;
//             r++;
//         }
//         else
//         {
//             hashtable[s[l]]--;
//             hashtableLength--;
//             l++;
//         }
//    }
//     if (hashtableLength - hashtable.Values.Max() <= k)
//     {
//         if (hashtableLength > maxLength)
//         {
//             maxLength = hashtableLength;
//         }
//     }

//     return maxLength;
// }

//2# Solution
//33ms, 46.12MB 18.52%, 15.57%
    // public int CharacterReplacement(string s, int k) {
    //     int maxLength = 0;
    //     Dictionary<int, int> hashtable = new Dictionary<int, int>();
    //     hashtable.Add(s[0], 1);
    //     int l = 0;
    //     int r = 1;

    //     int hashtableLength = 1;
    //     while (r < s.Length)
    //     {
    //         int mostFrequent = 0;
    //         foreach (var item in hashtable)
    //         {
    //             if (item.Value > mostFrequent)
    //             {
    //                 mostFrequent = item.Value;
    //             }
    //         }
    //         if (hashtableLength - mostFrequent <= k)
    //         {
    //             if (hashtableLength > maxLength)
    //             {
    //                 maxLength = hashtableLength;
    //             }
    //             if (!hashtable.TryAdd(s[r], 1))
    //             {
    //                 hashtable[s[r]]++;
    //             }
    //             hashtableLength++;
    //             r++;
    //         }
    //         else
    //         {
    //             hashtable[s[l]]--;
    //             hashtableLength--;
    //             l++;
    //         }
    //     }    
    //     if (hashtableLength - hashtable.Values.Max() <= k)
    //     {
    //         if (hashtableLength > maxLength)
    //         {
    //             maxLength = hashtableLength;
    //         }
    //     }
    //     return maxLength;
    // }

//3# Solution
//19ms, 43.68MB 29.02%, 52.13%
// static int MyFunction(string s, int k)
//     {
//         int maxLength = 0;
//         int[] hashtable = new int[26];
//         hashtable[s[0] - 'A']++;

//         int l = 0;
//         int r = 1;
//         int hashtableLength = 1;

//         while (r < s.Length)
//         {
//             int mostFrequent = 0;
//             foreach (int letterAmount in hashtable)
//             {
//                 if (letterAmount > mostFrequent)
//                 {
//                     mostFrequent = letterAmount;
//                 }
//             }

//             if (hashtableLength - mostFrequent <= k)
//             {
//                 if (hashtableLength > maxLength)
//                 {
//                     maxLength = hashtableLength;
//                 }
//                 hashtable[s[r] - 'A']++;
//                 hashtableLength++;
//                 r++;
//             }
//             else
//             {
//                 hashtable[s[l] - 'A']--;
//                 hashtableLength--;
//                 l++;
//             }
//         }
        
//         if (hashtableLength - hashtable.Max() <= k)
//         {
//             if (hashtableLength > maxLength)
//             {
//                 maxLength = hashtableLength;
//             }
//         }

//         return maxLength;
//     }

//4# Solution
//2ms, 42.56MB 79.09%, 92.62%
// static int MyFunction(string s, int k)
//     {
//         int[] letters = new int[26];
//         int l = 0;
//         int mostFrequent = 1;

//         for (int r = 0; r < s.Length; r++)
//         {
//             letters[s[r] - 'A']++;
//             if (letters[s[r] - 'A'] > mostFrequent)
//             {
//                 mostFrequent = letters[s[r] - 'A'];
//             }

//             if (r - l + 1 - mostFrequent > k)
//             {
//                 letters[s[l] - 'A']--;
//                 l++;
//             }
//         }

//         return s.Length - l;
//     }