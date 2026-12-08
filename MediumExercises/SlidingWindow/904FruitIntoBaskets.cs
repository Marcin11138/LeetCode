using System.Collections;

class FruitIntoBaskets
{
    static void Main(string[] args)
    {

        int[] fruits = [1, 2, 3, 2, 2];
        System.Console.WriteLine(MyFunction(fruits));
    }


}

//1# Solution
//30ms, 52.75MB 83.54%, 81.89%
//Because we have a limit of 2 different fruits, with unlimited amounts of them in the baskets..
//we can check with hashtable.Count, if we get above 2 we check if count is above maxcount, we set new maxcount to it
//becaue we are above limit we try to move our left  by 1, and decrement our count by 1 (as we are taking one element)
//we run one more check if count is above maxCount after our loop, and only the highest maxCount is returned.
// static int MyFunction(int[] fruits)
//     {
//         Dictionary<int, int> hashtable = new();

//         int count = 0;
//         int maxCount = 0;
//         int left = 0;

//         for (int i = 0; i < fruits.Length; i++)
//         {
//             if (!hashtable.TryAdd(fruits[i], 1))
//             {
//                 hashtable[fruits[i]]++;

//             }
//             count++;
//             if (hashtable.Count > 2)
//             {
//                 if (count - 1 > maxCount)
//                 {
//                     maxCount = count - 1;
//                 }
//                 count--;

//                 hashtable[fruits[left]]--;
//                 if (hashtable[fruits[left]] == 0)
//                 {
//                     hashtable.Remove(fruits[left]);
//                 }
//                 left++;
//             }
//         }
//         if (count > maxCount)
//         {
//             maxCount = count;
//         }

//         return maxCount;
//     }