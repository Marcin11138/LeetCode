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
        if(head.next == null)
        {
            return head;
        }
        
        
        ListNode result = MyFunction(head.next, n);
        
        if(head.val == result.val - n)
        {
           System.Console.WriteLine("a");
            head.next = result;
            
        }


        return result;


    }
}