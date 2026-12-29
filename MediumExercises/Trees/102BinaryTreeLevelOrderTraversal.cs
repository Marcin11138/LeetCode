class BinaryTreeLevelOrderTraversal
{

    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
    static void Main(string[] args)
    {
        TreeNode root = new TreeNode(3, new TreeNode(9), new TreeNode(20, new TreeNode(15), new TreeNode(7)));
       
        IList<IList<int>> result = MyFunction(root);
        
        foreach (var list in result)
        {
            foreach (var item in list)
            {
                System.Console.WriteLine(item);
            }
        }
    }

    
}

//1# Solution
//BFS solution.
//0ms, 47.61MB 100%, 63.39%
//We just go through depths using queues, we create Queue, and we add first treeNode to it as start (first level cant be bigger than 1 anyway).
//We run a while loop, that is running as long as the queue isnt empty. In the while loop we get our current count of queue and we create a int array with size of the count.
//Then we run for loop, that runs for the gotten queueCount, we dequeue a node and we add it to the array, then we add the left and right node if they exist to queue
//Because we got int count of the queue before, adding elements now wont change the already created variable. 
//Now it run for rest of count in (for loop), and it loops again (in while loop) if there are elements in quque. If its on last depth, naturally the next left and right wont exist, so the quque will be empty and the while loop ends.
// static IList<IList<int>> MyFunction(TreeNode root)
//     {
//         if (root == null) return [];

//         Queue<TreeNode> queue = new();
//         IList<IList<int>> depths = new List<IList<int>>();
//         queue.Enqueue(root);

//         while (queue.Count > 0)
//         {
//             int queueCount = queue.Count;
//             int[] depthValues = new int[queueCount];

//             for (int i = 0; i < queueCount; i++)
//             {
//                 TreeNode treeNode = queue.Dequeue();
//                 depthValues[i] = treeNode.val;

//                 if (treeNode.left != null)
//                 {
//                     queue.Enqueue(treeNode.left);
//                 }
//                 if (treeNode.right != null)
//                 {
//                     queue.Enqueue(treeNode.right);
//                 }
//             }
//             depths.Add(depthValues);

//         }

//         return depths;
//     }