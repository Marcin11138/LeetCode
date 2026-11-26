class MinimumSizeSubarraySum
{
    static void Main(string[] args)
    {
        int target = 11;
        int[] nums = [1, 1, 1, 1, 1, 1, 1, 1];


        if (args.Length > 0 && args[0] == "tests")
        {
            int testResult;
            int expected;

            int[] _nums;
            int _target;
            //test1
            _target = 7;
            _nums = [2, 3, 1, 2, 4, 3];

            testResult = MyFunction(_nums, _target);
            expected = 2;
            if (testResult == expected)
            {
                System.Console.WriteLine("Test 1 Pass. \nExpected: " + expected + " Got: " + testResult);
            }
            else
            {
                Console.WriteLine("Test 1 Fail. \nExpected: " + expected + " Got: " + testResult);
            }

            //test2
            _target = 4;
            _nums = [2, 3, 1, 2, 4, 3];

            testResult = MyFunction(_nums, _target);
            expected = 1;
            if (testResult == expected)
            {
                System.Console.WriteLine("Test 2 Pass. \nExpected: " + expected + " Got: " + testResult);
            }
            else
            {
                Console.WriteLine("Test 2 Fail. \nExpected: " + expected + " Got: " + testResult);
            }

            //test3
            _target = 11;
            _nums = [1, 1, 1, 1, 1, 1, 1, 1];

            testResult = MyFunction(_nums, _target);
            expected = 0;
            if (testResult == expected)
            {
                System.Console.WriteLine("Test 3 Pass. \nExpected: " + expected + " Got: " + testResult);
            }
            else
            {
                Console.WriteLine("Test3 Fail. \nExpected: " + expected + " Got: " + testResult);
            }

        }
        else
        {
            Console.WriteLine(MyFunction(nums, target));

        }
    }

    static int MyFunction(int[] nums, int target)
    {
        int left = 0;
        int right = 1;
        int sum = nums[0];
        int minimalLength = 0;

        while (right > left)
        {
            if (sum < target)
            {
                if (right < nums.Length)
                {
                    sum = sum + nums[right];
                    right++;
                }
                else
                {
                    break;
                }
            }
            else
            {
                if (minimalLength == 0 || right - left < minimalLength)
                {
                    minimalLength = right - left;
                }
                sum = sum - nums[left];
                left++;
            }
        }

        return minimalLength;
    }
}


//1# Attempt 
//0ms, 54.46MB 100%, 35.15%
//Two pointers solution, our leftPointer is at start index and rightPointer is at startIndex +1.
//We instance our sum with first entry in array[0]. 
//We start a while loop, until right > left. But we will break the loop manually later.
//We have 2 main ifs, if sum is < than target, then we add the element of rightPointer to sum. And we move it forward.
//If its else, it means that its either == or is > than target. Here we check if our length which is right - left is smaller than minimalLength.
//If it is we set minimalLength = length
//We remove the element at leftPointer from sum and we move if forward.

//We manually break the loop on first main condition, if the right > nums.Length. As the current sum value is max it can be, so it will never will be higher.
//If minimalLength didnt swap because we didnt found our target >=, we just return the default 0.

//
// static int MyFunction(int[] nums, int target)
//     {
//         int left = 0;
//         int right = 1;
//         int sum = nums[0];
//         int minimalLength = 0;

//         while (right > left)
//         {
//             if (sum < target)
//             {
//                 if (right < nums.Length)
//                 {
//                     sum = sum + nums[right];
//                     right++;
//                 }
//                 else
//                 {
//                     break;
//                 }
//             }
//             else 
//             {
//                 if (minimalLength == 0 || right - left < minimalLength)
//                 {
//                     minimalLength = right - left;
//                 }
//                 sum = sum - nums[left];
//                 left++;
//             }
//         }
        
//         return minimalLength;
//     }