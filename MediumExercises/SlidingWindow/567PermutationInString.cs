#:property Optimize=false
#:property DebugType=portable

class PermutationInString
{
    static void Main(string[] args)
    {
        string s1 = "abc";
        string s2 = "ccccbbbbaaaa";

        System.Console.WriteLine(MyFunction(s1, s2));
    }

    static bool MyFunction(string s1, string s2)
    {
        if (s2.Length < s1.Length)
        {
            return false;
        }
        int left = 0;
        int right = s1.Length - 1;
        int s1Sum = 0;
        int s2Sum = 0;
        Dictionary<int, int> s1Dictionary = new();

        for (int i = 0; i < s1.Length; i++)
        {
            s1Sum = s1Sum + s1[i];
            if (!s1Dictionary.TryAdd(s1[i], 1))
            {
                s1Dictionary[s1[i]]++;
            }
        }

        for (int i = left; i <= right; i++)
        {
            s2Sum = s2Sum + s2[i];
        }

        if (s2Sum == s1Sum)
        {
            bool check = CheckLetters(s1.Length, new Dictionary<int, int>(s1Dictionary), s2.Substring(right - (s1.Length - 1), s1.Length));
            if (check == true)
            {
                return true;

            }
        }

        while (right < s2.Length - 1)
        {
            s2Sum = s2Sum - s2[left];
            left++;
            right++;
            s2Sum = s2Sum + s2[right];
            if (s2Sum == s1Sum)
            {
                bool check = CheckLetters(s1.Length, new Dictionary<int, int>(s1Dictionary), s2.Substring(right - (s1.Length - 1), s1.Length));

                if (check)
                {
                    return true;
                }
            }

        }
        return false;
    }

    static bool CheckLetters(int target, Dictionary<int, int> dictionary, string s2Characters)
    {
        int count = 0;

        for (int i = 0; i < s2Characters.Length; i++)
        {
            if (dictionary.ContainsKey(s2Characters[i]) && dictionary[s2Characters[i]] > 0)
            {
                count++;
                dictionary[s2Characters[i]]--;
            }
        }
        if (count == target)
        {
            return true;
        }
        return false;
    }
}