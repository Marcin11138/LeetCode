using System.IO.Pipelines;

public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

class RemoveNthNodeFromEndOfList
{
    static void Main(string[] args)
    {
        ListNode head = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4, new ListNode(5)))));
        int n = 2;
        ListNode result = MyFunction(head, n);
        while(result != null)
        {
            System.Console.WriteLine(result.val);
            result = result.next;
        }

    
    }

   
}

//1# Solution
//0ms, 41.20MB 100%, 81.88%
//We set two pointers both start at head, we use one of these nodes to check the length of head. 
// If length is 1 and n is 1 we return null. 
//We create variable int count, we set it to length - n + 1
// If the count is at 1, it means that we are at the node we have delete, so we set our head as next node and we return head.
//Now we run our loop, we decrement our count by 1 on each loop, if we get to 1 (which is one node before the node that we need to delete) we set this node next to node after next node so node.next.next.
//If we didnt got to count 1 yet, we set our slowNode to next node. It repeats until it hit 1. 


//  static ListNode MyFunction(ListNode head, int n)
//     {
//         ListNode slowNode = head;
//         ListNode countNode = head;
//         int length = 0;
//         while(countNode != null)
//         {
//             length++;
//             countNode = countNode.next;
//         }
//         if(length == 1 && n == 1)
//         {
//             return null;
//         }

//         int count = length - n + 1;
//         if(count == 1)
//         {
//             head = head.next;
//             return head;
//         }
//         while(slowNode != null)
//         {
//             count--;
//             if(count == 1)
//             {
//                 slowNode.next = slowNode.next.next;
//             }
//             slowNode = slowNode.next;
//         }
//         return head;
//     }
