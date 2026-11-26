class LongestRepeatingCharacterReplacement
{
    static void Main(string[] args)
    {
        string s = "AABABBA";
        int k = 1;

        System.Console.WriteLine(MyFunction(s, k));
    }
    
    static int MyFunction(string s, int k)
    {
        int maxLength = 0;
        Dictionary<int, int> hashtable = new Dictionary<int, int>
        {
            { s[0], 1 }
        };
        int l = 0;
        int r = 1;

        int hashtableLength = 1;
        while (r < s.Length)
        {
            var maxValue = hashtable.MaxBy(l => l.Value);
     
            if (hashtableLength - maxValue.Value <= k)
            {
                if (hashtableLength > maxLength)
                {
                    maxLength = hashtableLength;
                }

                
                while (r < s.Length)
                {
                    if (s[r] == maxValue.Key)
                    {
                        hashtable[s[r]]++;
                        hashtableLength++;
                        r++;
                    }
                    else
                    {
                        if (!hashtable.TryAdd(s[r], 1))
                        {
                            hashtable[s[r]]++;
                        }
                        hashtableLength++;
                        r++;
                        break;
                    }
                }


            }
            else
            {
                hashtable[s[l]]--;
                hashtableLength--;
                l++;
            }
        }

        if (hashtableLength - hashtable.Values.Max() <= k)
        {

            if (hashtableLength > maxLength)
            {
                maxLength = hashtableLength;
            }
        }

        return maxLength;
    }
}