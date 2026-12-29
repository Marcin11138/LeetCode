class FindPeakElement
{
    static void Main(string[] args)
    {
        int[] nums = [3,4,5,6,1,2];
        
        System.Console.WriteLine(MyFunction(nums));
    }

    
}

//1# Solution
//0ms, 42.18MB 100%, 56.59%
//BinarySearch solution.

//We set our left (first element), right (last element), middle (element in middle).
//We set a loop. Which condition dosnt matter too much here. It would if 3 of same numbers could be in a row, but they cant be in this exercise.
//On every loop we set our middle, then we check if we can check right side of middle (+ 1), if we can we check if the number there is higher.
//If not, we check if the number on the left is higher. 
//If both are not true, we return our current middle position, as the left or right side arent higher which means that our middle is a peak.

// static int MyFunction(int[] nums)
//     {
//         int left = 0;
//         int right = nums.Length - 1;
//         int middle;

//         while (right - left >= 0)
//         {
//             middle = (right + left) / 2;
      
//             if(middle + 1 < nums.Length && nums[middle + 1] > nums[middle])
//             {
//                 left = middle + 1;
//             }
//             else if( middle - 1 >= 0 && nums[middle - 1] > nums[middle])
//             {   
//                 right = middle -1;  
//             }
//             else
//             { 
//                 return middle;
//             }
//         }

//         return -1;
//     }