using System.Numerics;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;

class PeakIndexInAMountainArray
{
    static void Main(string[] args)
    {
        int[] arr = [3,4,5,1];
        

        System.Console.WriteLine(MyFunction(arr));
    }

    
}
//1# Solution 0ms, 67.33MB 100%, 68.60%  || O(log(n)) solution
//Binary search solution, we set leftPos at start of array, rightPos on end of array.
//We calculate middle from their range / 2
//We check on left and right of middle. If one side is bigger, we limit our next search to this side.
//If none of the sides is bigger, we are at the peak. So we return middle. 

// static int MyFunction(int[] arr)
//     {
//         int leftPos = 0;
//         int rightPos = arr.Length - 1;
//         int middle;

//         while(rightPos - leftPos > 1)
//         {
//             middle = (rightPos + leftPos) /2;
//             int middlePlusOne;
//             int middleMinusOne;

//             middlePlusOne = middle + 1 < arr.Length -1 ? middle + 1 : middle;
//             middleMinusOne = middle - 1 > 0 ? middle - 1 : middle;

//             if(arr[middleMinusOne] > arr[middle])
//             {
//                 rightPos = middle;
//             }
//             else if(arr[middlePlusOne] > arr[middle])
//             {
//                 leftPos = middle;
//             }
//             else
//             {
//                 return middle;
//             }
//         }
//        return 0;
//     }