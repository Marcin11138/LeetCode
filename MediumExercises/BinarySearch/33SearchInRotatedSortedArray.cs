using System.Data;
using System.Reflection.Metadata.Ecma335;

class SearchInRotatedSortednumsay
{
    static void Main(string[] args)
    {
        int[] nums = [1,3];
        int target = 3;

        System.Console.WriteLine(MyFunction(nums, target));
    }

  

}

//1# Solution 
//0ms, 41.86MB 100%, 33.53%
//BinarySearch solution.

    //   static int MyFunction(int[] nums, int target)
    //     {
//Check if there is only one element in array, if there is check if the element is target if not return -1.      
    //         if (nums.Length == 1)
    //         {
    //             if (nums[0] == target) return 0;
    //             return -1;
    //         }
//Set left and right position.
    //         int left = 0;
    //         int right = nums.Length - 1;

    //         while ((right - left) > 0)
    //         {
//Get middle value of the current array range.
    //            int middle = (left + right) / 2;
//If the calculated middle is target, return the middle index.
    //             if (nums[middle] == target)
    //             {
    //                 return middle;
    //             }

//We set up sorted int, if the left side is sorted (from middle) we set it to 1, if the right side is sorted we set it to 2.
    //             int sorted = 0;
    //             if (nums[middle] < nums[right])
    //             {
    //                 sorted = 2;
    //             }
    //             else if (nums[middle] >= nums[left])
    //             {
    //                 sorted = 1;
    //             }
//If sorted is 2 (Right side) we check if target is above middle and below right, if it is it means that the target is in this range. 
//So we set left to = middle + 1 (Because we already checked the middle, we dont need to recheck it).
//If the target isnt in the range, we set our range to other site.
    //             if (sorted == 2)
    //             {
    //                 if (target > nums[middle] && target <= nums[right])
    //                 {
    //                     left = middle + 1;
    //                 }
    //                 else
    //                 {
    //                     right = middle - 1;
    //                 }
    //             }
//Same as with sorted = 2, but just on the left side, so if target < middle and target >= left we set left side, otherwise right side.
    //             else
    //             {
    //                 if (target < nums[middle] && target >= nums[left])
    //                 {
    //                     right = middle - 1;
    //                 }
    //                 else
    //                 {
    //                     left = middle + 1;
    //                 }
    //             }
    //         }
//Check for leftovers from the loop.
    //         if(right < nums.Length -1 && right > 0 && nums[right] == target)
    //         {
    //             return right;
    //         }
    //         if(nums[left] == target)
    //         {
    //             return left;
    //         }

    //         return -1;
    //     }
    // }