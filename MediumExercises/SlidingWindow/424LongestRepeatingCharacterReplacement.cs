class LongestRepeatingCharacterReplacement
{
    static void Main(string[] args)
    {
        string s = "BAAA";
        int k = 1;

        System.Console.WriteLine(MyFunction(s, k));
    }

    static int MyFunction(string s, int k)
    {
      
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