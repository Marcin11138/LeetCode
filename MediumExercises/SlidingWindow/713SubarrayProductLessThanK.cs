class SubarrayProductLessThanK
{
    static void Main(string[] args)
    {
        int[] nums = [10, 5, 2, 6];
        int k = 100;

        System.Console.WriteLine(MyFunction(nums, k));
    }

    static int MyFunction(int[] nums, int k)
    {
        //prefix solution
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