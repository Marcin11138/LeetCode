class FindMinimumInRotatedSortedArray
{
    static void Main(string[] args)
    {
        int[] nums = [266, 267, 268, 269, 271, 278, 282, 292, 293, 298, 6, 9, 15, 19, 21, 26, 33, 35, 37, 38, 39, 46, 49, 54, 65, 71, 74, 77, 79, 82, 83, 88, 92, 93, 94, 97, 104, 108, 114, 115, 117, 122, 123, 127, 128, 129, 134, 137, 141, 142, 144, 147, 150, 154, 160, 163, 166, 169, 172, 173, 177, 180, 183, 184, 188, 198, 203, 208, 210, 214, 218, 220, 223, 224, 233, 236, 241, 243, 253, 256, 257, 262, 263];
        System.Console.WriteLine(MyFunction(nums));
    }
    
}

//1# Solution
//0ms, 41.30MB 100%, 69.30%

//Binary search solution. Left on first element, right on last element, middle is mid of these two. Lowest as start is just value on position middle.
//As long as right - left is >= 0 run the while loop. In practice we run it until we hit break as last loop, or if we get the lowest value faster.
//We set middle point again on start of each loop, if nums[middle] is lower than current lowest, we set the value as new lowest.
//If number on the right is smaller than our middle point, we set our left pointer at middle + 1 (+1, as we dont need to check this value again)
//otherwise the number on the left is smaller, we set our right pointer to middle -1.
//If both of these arent true, but the value on the left of middle is lower, we set our pointer to middle -1.
//Of none of these are true, break the loop as we cant find lower number in the array.
//We return the lowest number we got at the end.
// static int MyFunction(int[] nums)
//     {
//         int left = 0;
//         int right = nums.Length - 1;
//         int middle = (left + right) / 2;
//         int lowest = nums[middle];

//         while ((right - left) >= 0)
//         {
//             middle = (left + right) / 2;

//             if (nums[middle] < lowest)
//             {
//                 lowest = nums[middle];
//             }

//             if (nums[right] < nums[middle])
//             {
//                 left = middle + 1;
//             }
//             else if (nums[left] < nums[middle])
//             {
//                 right = middle - 1;
//             }
//             else if (middle - 1 > 0 && nums[middle - 1] < lowest)
//             {
//                 right = middle - 1;
//             }
//             else
//             {
//                 break;
//             }
//         }

//         return lowest;
//     }