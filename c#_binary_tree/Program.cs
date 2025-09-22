namespace c__binary_tree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BinaryTree tree = new BinaryTree(5);
            tree.Add(10);
            tree.Add(20);
            tree.Add(3);
            tree.Add(2);
            tree.Add(6);
            tree.InOrder();
            Console.WriteLine("---------------------------");
            tree.postOrder();
            Console.WriteLine("---------------------------");
            tree.preOrder();
        }
    }
    class BinaryTree
    {
        Node root;
        public BinaryTree(int root) { this.root = new Node(root); }
        public void Add(int num) { root.Add(num); }

        public void InOrder(Node node = null)
        {
            if (node == null) node = root;

            if (node.leftChild != null)
                InOrder(node.leftChild);
            Console.WriteLine(node.value);
            if (node.rightChild != null)
                InOrder(node.rightChild);
        }
        public void postOrder(Node node = null)
        {
            if (node == null) node = root;

            if (node.leftChild != null)
                postOrder(node.leftChild);
            if (node.rightChild != null)
                postOrder(node.rightChild);
            Console.WriteLine(node.value);
        }

        public void preOrder(Node node = null)
        {
            if (node == null) node = root;

            Console.WriteLine(node.value);
            if (node.leftChild != null)
                preOrder(node.leftChild);
            if (node.rightChild != null)
                preOrder(node.rightChild);
        }

        //public void InOrder() { root.InOrder(); }
        //public void postOrder() { root.postOrder(); }
        //public void preOrder() { root.preOrder(); }
    }
    class Node
    {
        public Node leftChild = null;
        public Node rightChild = null;
        public int value;
        public Node(int num) { value = num; }
        public void Add(int num)
        {
            if (value > num)
            {
                if (leftChild == null)
                    leftChild = new Node(num);
                else
                    leftChild.Add(num);
            }
            else
            {
                if (rightChild == null)
                    rightChild = new Node(num);
                else
                    rightChild.Add(num);
            }
        }
        //public void InOrder()
        //{
        //    if (leftChild != null)
        //        leftChild.InOrder();
        //    Console.WriteLine(value);
        //    if (rightChild != null)
        //        rightChild.InOrder();
        //}
        //public void postOrder()
        //{
        //    if (leftChild != null)
        //        leftChild.postOrder();
        //    if (rightChild != null)
        //        rightChild.postOrder();
        //    Console.WriteLine(value);
        //}
        //public void preOrder()
        //{
        //    Console.WriteLine(value);
        //    if (leftChild != null)
        //        leftChild.postOrder();
        //    if (rightChild != null)
        //        rightChild.postOrder();
        //}
    }
}
