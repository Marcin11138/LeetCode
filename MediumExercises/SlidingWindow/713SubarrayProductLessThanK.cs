using System.Security.AccessControl;
//TODO: upg
class SubarrayProductLessThanK
{
    static void Main(string[] args)
    {
        int[] nums = [686, 28, 455, 675, 605, 29, 942, 48, 502, 889, 854, 206, 231, 796, 272, 565, 887, 969, 558, 13, 22, 455, 145, 804, 15];
        int k = 515854;

        System.Console.WriteLine(MyFunction(nums, k));
    }

    static int MyFunction(int[] nums, int k)
    {
        int count = 0;
        int product = 1;
        int left = 0;

        for (int right = 0; right < nums.Length; right++)
        {
            product = product * nums[right];

            while(left <= right && product >= k)
            {
                product = product / nums[left];
                left++;
            }

            count = count + (right - left + 1);
            
            
        }

        return count;

    }
}

//#1 Solution
//485ms, 54.66MB 5.69%, 91.06%
//Brute force solution, we check first number, with all numbers after first number. 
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

//2# Attempt
//4ms, 55.4MB 55.83%, 38.33%
//  static int MyFunction(int[] nums, int k)
//     {
//         int count = 0;
//         int product = 1;
//         int left = 0;

//         for (int right = 0; right < nums.Length; right++)
//         {
//             product = product * nums[right];

//             while(left <= right && product >= k)
//             {
//                 product = product / nums[left];
//                 left++;
//             }

//             count = count + (right - left + 1);
            
            
//         }

//         return count;

//     }