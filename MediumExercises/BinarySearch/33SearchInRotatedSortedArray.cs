using System.Data;

class SearchInRotatedSortednumsay
{
    static void Main(string[] args)
    {
        int[] nums = [5,1,2,3,4];
        int target = 1;

        System.Console.WriteLine(MyFunction(nums, target));
    }

    static int MyFunction(int[] nums, int target)
    {
        if(nums.Length == 1)
        {
            if(nums[0] == target)
            {
                return 0;
            }
            else return -1;
        }
        int left = 0;
        int right = nums.Length -1;
        int middle = (left + right) / 2;



        while ((right - left) >= 1)
        {

             middle = (left + right) / 2;

            if (nums[left] == target)
            {
                return left;
            }
            if (nums[right] == target)
            {
                return right;
            }
            if (nums[middle] == target)
            {
                return middle;
            }
            if (target > nums[left] && target < nums[middle])
            {
                right = middle -1;
            }
            else if (target > nums[middle] || target < nums[right])
            {

                left = middle + 1;
            }
            else
            {
                // System.Console.WriteLine(left + " " + right);
                // [5,1,2,3,4];
                return -1;
            }
        }


        return -1;
    }
}