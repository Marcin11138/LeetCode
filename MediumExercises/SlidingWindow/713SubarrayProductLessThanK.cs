using System.Security.AccessControl;

class SubarrayProductLessThanK
{
    static void Main(string[] args)
    {
        int[] nums = new int[] { 10, 5, 2, 6 };
        int k = 100;

        System.Console.WriteLine(MyFunction(nums, k));
    }

    static int MyFunction(int[] nums, int k)
    {
        int[] prefixSum = new int[nums.Length + 1];
        int count = 0;
        prefixSum[0] = 1;

        for (int i = 1; i < nums.Length + 1; i++)
        {
            
            prefixSum[i] = prefixSum[i -1] * nums[i ];
            
        }
        int left = 0;
        int right = 1;
        int product = nums[0];

        while (left < nums.Length)
        {
            if (product < k)
            {
                count++;
                if (right < nums.Length - 1)
                {
                    right++;

                }
                else
                {
                    left++;
                }
            }
            else
            {
                left++;
            }
            System.Console.WriteLine(prefixSum[left]);
            product = prefixSum[right] / prefixSum[left];

        }
        return count;
    }
}

//#1 Solution
//485ms, 54.66MB 5.69%, 91.06%
//Two pointers solution, we check first number, with all numbers after first number. 
//Works, it just dosnt work good with huge amount of  data.

// static int MyFunction(int[] nums, int k)
//     {
//         int left = 0;
//         int count = 0;

//         while (left < nums.Length)
//         {
//             int product = nums[left];
//             if (product < k)
//             {
//                 count++;

//             }
//             for (int i = left + 1; i < nums.Length; i++)
//             {
//                 product *= nums[i];

//                 if (product < k)
//                 {
//                     count++;

//                 }
//                 if (product >= k)
//                 {
//                   break;
//                 }
//             }
//             left++;
//         }

//         return count;
//     }