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

    static ListNode MyFunction(ListNode head, int n)
    {
        
        ListNode slowNode = head;
        ListNode fastNode = head;
        int length = 0;
        while(fastNode != null)
        {
            length++;
            fastNode = fastNode.next;
        }
        if(length == 1 && n == 1)
        {
            return null;
        }
        int count = length - n + 1;
        if(count == 1)
        {
            head = head.next;
            return head;
        }
        while(slowNode != null)
        {
            count--;
            if(count == 1)
            {
                slowNode.next = slowNode.next.next;
            }
            slowNode = slowNode.next;

        }


         
        
      

        return head;
    }
}