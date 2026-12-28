class SearchA2DMatrix
{
    static void Main(string[] args)
    {
        int[][] matrix = new int[][] { new int[] { 1 }};
        int target = 0;

        System.Console.WriteLine(MyFunction(matrix, target));
    }

    
}

//1# Solution
//0ms, 43.44MB 100%, 48.29%
//BinarySearch solution. 
//We check rows, we start in middle row, if the target is below first entry value in middle row  we set our right  to middle -1;
// if the target is above last entry in middle row we set our left to middle +1;
//If the target is above (or ==) of first entry in row and the target is below or is the last entry in the row.
//We run additional binary search just for this row to check if it have the target value or not, it returns true if yes, false if not.
// static bool MyFunction(int[][] matrix, int target)
//     {
//         int matrixChildSize = matrix[0].Length - 1;
//         int left = 0;
//         int right = matrix.Length - 1;
//         int middle;

//         while (right - left >= 0)
//         {
//             middle = (int)Math.Round(((left + right + 1) / 2) + 0.01);
//             if (target >= matrix[middle][0] && target <= matrix[middle][matrixChildSize])
//             {
//                 bool binarySearch = BinarySearch(matrix[middle], target);
//                 return binarySearch;
//             }

//             if (target < matrix[middle][0])
//             {
//                 right = middle - 1;
//             }
//             else if (target > matrix[middle][matrixChildSize])
//             {
//                 left = middle + 1;
//             }
//         }
//         return false;
//     }

//     static bool BinarySearch(int[] nums, int target)
//     {
//         int left = 0;
//         int right = nums.Length - 1;
//         int middle;

//         while (right - left >= 0)
//         {
//             middle = (right + left) /2;
        
//             if(nums[middle] == target)
//             {
//                 return true;
//             }
            
//             if(target > nums[middle])
//             {
//                 left = middle +1;
//             }
//             else if(target < nums[middle])
//             {
//                 right = middle -1;
//             }
           
//         }
//         return false;
//     }