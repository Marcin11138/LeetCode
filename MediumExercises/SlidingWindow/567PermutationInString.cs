class PermutationInString
{
    static void Main(string[] args)
    {
        string s1 = "ab";
        string s2 = "eidbaooo";


        System.Console.WriteLine(MyFunction(s1, s2));
    }

    static bool MyFunction(string s1, string s2)
    {
        int left = 0;
        int right = s1.Length - 1;
        char[] s1CharArray = s1.ToCharArray();
        int count = 0;

        while (right < s2.Length)
        {
            for (int i = left; i < right; i++)
            {
                foreach (char item in s1CharArray)
                {
                    if(s2[i] == item)
                    {
                        
                    }
                }
            }
        }


        return false;
    }
}