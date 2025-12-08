using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Tree
{
    internal class DoubleATree : IEnumerable
    {
        public Node head = null;
        public int Count = 0;

        private Node _node = null;

        public int this[int index]
        {
            get
            {
                Node node = head;
                int _num = index;

                _DFS(node, ref _num);

                return _node.Data;
            }
        }

        public void _DFS(Node node, ref int num)
        {
            if (num == 0) this._node = node;

            if (node.Left != null && num > 0) { num--; _DFS(node.Left, ref num); }
            if (node.Right != null && num > 0) { num--; _DFS(node.Right, ref num); }
        }


        // -----------------------------------------------------
        //private Node _node = null;
        //private int findIndex = 0;
        //public int this[int index]
        //{
        //    get
        //    {
        //        Node node = head;
        //        findIndex = index;

        //        _DFS(node);

        //        return _node.Data;
        //    }
        //}

        //public void _DFS(Node node)
        //{
        //    if (findIndex == 0) this._node = node;

        //    if (node.Left != null && findIndex > 0) { findIndex--; _DFS(node.Left); }
        //    if (node.Right != null && findIndex > 0) { findIndex--; _DFS(node.Right); }
        //}
        // -----------------------------------------------------


        public void Add(int data)
        {
            head = AddRecursive(head, data);

            //if (head == null) { head = new Node(data); return; }
            //AddNode(head, data);
            Count++;
        }

        //public void AddNode(Node currentNode, int data)
        //{
        //    if (data > currentNode.Data && currentNode.Right == null) { currentNode.Right = new Node(data); return; }
        //    if (data > currentNode.Data && currentNode.Right != null) AddNode(currentNode.Right, data);
        //    if (data < currentNode.Data && currentNode.Left == null) { currentNode.Left = new Node(data); return; }
        //    if (data < currentNode.Data && currentNode.Left != null) AddNode(currentNode.Left, data);
        //}

        private Node AddRecursive(Node node, int data)
        {
            if (node == null) { return new Node(data); }

            if (node.Data > data) { node.Left = AddRecursive(node.Left, data); }
            else if (node.Data < data) { node.Right = AddRecursive(node.Right, data); }
            else if (node.Data == data) { node.Right = AddRecursive(node.Right, data); }

            return node;
        }

        public void Remove(int data)
        {
            head = RemoveNode(head, data);

            Count--;
        }

        public Node RemoveNode(Node node, int data)
        {
            if (node == null) return null;

            if (data > node.Data) node.Right = RemoveNode(node.Right, data);
            else if (data < node.Data) node.Left = RemoveNode(node.Left, data);
            else
            {
                if (node.Right == null)
                    return node.Left;
                if (node.Left == null)
                    return node.Right;

                Node minLeftOfRightNode = minLeftOfRight(node.Right);
                node.Data = minLeftOfRightNode.Data;
                node.Right = RemoveNode(node.Right, minLeftOfRightNode.Data);
            }

            return node;
        }

        public Node minLeftOfRight(Node Node)
        {
            if (Node.Left == null) return Node;

            while (Node.Left != null) { Node = Node.Left; }

            return Node;
        }

        public void DFS(Node node)
        {
            Console.WriteLine(node.Data);

            if (node.Left != null) { DFS(node.Left); }
            if (node.Right != null) { DFS(node.Right); }
        }

        public void BFS(Node node)
        {
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(node);

            while (queue.Count > 0)
            {
                Node currentNode = queue.Dequeue();
                Console.WriteLine(currentNode.Data);

                if (currentNode.Left != null)
                    queue.Enqueue(currentNode.Left);
                if (currentNode.Right != null)
                    queue.Enqueue(currentNode.Right);
            }
        }

        public IEnumerable<Node> BFS2(Node node)
        {
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(node);

            while (queue.Count > 0)
            {
                Node currentNode = queue.Dequeue();

                if (currentNode.Left != null)
                    queue.Enqueue(currentNode.Left);
                if (currentNode.Right != null)
                    queue.Enqueue(currentNode.Right);

                yield return currentNode;
            }
            yield return null;
        }

        public IEnumerator GetEnumerator()
        {
            //return new DFS_Enumerator(this);
            return new BFS_Enumerator(this);
        }
    }
}
