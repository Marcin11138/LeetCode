
using System.ComponentModel;

class PermutationInString
{
    static void Main(string[] args)
    {
        string s1 = "abc";
        string s2 = "ccccbbbbaaaa";

        System.Console.WriteLine(MyFunction(s1, s2));
    }

    
   
}

//1# Solution
//17ms, 45.5MB 40%, 37.86%
//SlidingWindow solution with adding ASCII values of char to sum, and checking if current sum is the sum we want.
//The problem the sum creates is that there are other configurations of elements that can give same sum. So we have to
//check if the sum of window have all the same elements that are in s1.
// static bool MyFunction(string s1, string s2)
//     {
//         if (s2.Length < s1.Length)
//         {
//             return false;
//         }
//         int left = 0;
//         int right = s1.Length - 1;
//         int s1Sum = 0;
//         int s2Sum = 0;
//         Dictionary<int, int> s1Dictionary = new();

//         for (int i = 0; i < s1.Length; i++)
//         {
//             s1Sum = s1Sum + s1[i];
//             if (!s1Dictionary.TryAdd(s1[i], 1))
//             {
//                 s1Dictionary[s1[i]]++;
//             }
//         }

//         for (int i = left; i <= right; i++)
//         {
//             s2Sum = s2Sum + s2[i];
//         }

//         if (s2Sum == s1Sum)
//         {
//             bool check = CheckLetters(s1.Length, new Dictionary<int, int>(s1Dictionary), s2.Substring(right - (s1.Length - 1), s1.Length));
//             if (check == true)
//             {
//                 return true;
//             }
//         }
//         while (right < s2.Length - 1)
//         {
//             s2Sum = s2Sum - s2[left];
//             left++;
//             right++;
//             s2Sum = s2Sum + s2[right];
//             if (s2Sum == s1Sum)
//             {
//                 bool check = CheckLetters(s1.Length, new Dictionary<int, int>(s1Dictionary), s2.Substring(right - (s1.Length - 1), s1.Length));

//                 if (check)
//                 {
//                     return true;
//                 }
//             }
//         }
//         return false;
//     }

//     static bool CheckLetters(int target, Dictionary<int, int> dictionary, string s2Characters)
//     {
//         int count = 0;
//         for (int i = 0; i < s2Characters.Length; i++)
//         {
//             if (dictionary.ContainsKey(s2Characters[i]) && dictionary[s2Characters[i]] > 0)
//             {
//                 count++;
//                 dictionary[s2Characters[i]]--;
//             }
//             else
//             {
//                return false; 
//             } 
//         }
//         if (count == target)
//         {
//             return true;
//         }
//         return false;
//     }

//2# Solution
//2ms, 42.19MB 99.29%, 91.43%
//In this solution, we use the fact that there is 26 lower case alphabet chars. So we can create an array of size of 26. 
//Lowercases in ASCII start at "a" 97, so if we subtract a from every number we go through we can increment it in array.

//Then we start our for loop, and we check if the current element of s2 is over 1, if its is we subtract from our missing count.
//We run one more if, if the count of current window is more than length of s1, we add back the left pointer to the array,
//And we increment missing.
// If the missing is at 0, it means that we found our permutation. 

// static bool MyFunction(string s1, string s2)
//     {
//         if (s2.Length < s1.Length)
//         {
//             return false;
//         }

//         int[] s1Array = new int[26];
//         for (int i = 0; i < s1.Length; i++)
//         {
//             s1Array[s1[i] - 'a']++;       
//         }
//         int missing = s1.Length;

//         for (int i = 0; i < s2.Length; i++)
//         {
//             if(s1Array[s2[i] - 'a']-- > 0)
//             {
//                 missing--;
//             }

//             if (i >= s1.Length && s1Array[s2[i - s1.Length] - 'a']++ >= 0)
//             {
//                 missing++;
//             }

//             if(missing == 0)
//             {
//                 return true;
//             }

//         }
//         return false;
//     }